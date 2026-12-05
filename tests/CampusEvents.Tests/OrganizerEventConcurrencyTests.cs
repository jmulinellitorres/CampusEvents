using System.Data.Common;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
	[Theory]
	[InlineData("publish", true)]
	[InlineData("publish", false)]
	[InlineData("organizer-cancel", true)]
	[InlineData("organizer-cancel", false)]
	[InlineData("administrator-cancel", true)]
	[InlineData("administrator-cancel", false)]
	[InlineData("registration-cancel", true)]
	[InlineData("registration-cancel", false)]
	[InlineData("register", true)]
	[InlineData("register", false)]
	public async Task EventWriters_ForcedSqlLockOrder_PreservesInvariants(string pair, bool firstOperationWins)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var gate = new EventLockGate();
		using var baseline = CreateHost(database, clock);
		using var host = baseline.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
		{
			services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
			services.RemoveAll<ApplicationDbContext>();
			services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(database.ConnectionString)
				.AddInterceptors(gate));
		}));
		var (ownerId, otherId) = await AccountsAsync(host);
		await GrantAdministratorAsync(host, OtherEmail);
		var categoryId = await CategoryAsync(database);
		var startStatus = pair == "publish" ? EventStatus.Draft : EventStatus.Published;
		var id = await EventAsync(database, categoryId, ownerId, "Controlled Event", startStatus);
		int registrationId = 0;
		string participantId;
		await using (var setup = database.CreateContext())
		{
			participantId = await setup.Users.Where(u => u.Email == ParticipantEmail).Select(u => u.Id).SingleAsync();
			if (pair == "registration-cancel")
			{
				var registration = new Registration { EventId = id, UserId = participantId, CreatedAt = clock.GetUtcNow().UtcDateTime };
				setup.Registrations.AddRange(registration,
					new Registration { EventId = id, UserId = otherId, CreatedAt = registration.CreatedAt });
				await setup.SaveChangesAsync();
				registrationId = registration.Id;
			}
			if (pair == "register")
			{
				(await setup.Events.SingleAsync(item => item.Id == id)).Capacity = 1;
				await setup.SaveChangesAsync();
			}
		}

		using var owner = Browser(host);
		using var lifecycleOwner = Browser(host);
		using var participant = Browser(host);
		using var admin = Browser(host);
		await SignInAsync(owner, OwnerEmail);
		await SignInAsync(lifecycleOwner, OwnerEmail);
		await SignInAsync(participant, ParticipantEmail);
		await SignInAsync(admin, OtherEmail);
		var start = clock.GetLocalNow().DateTime.AddMinutes(-30);
		var edit = ValidFields(categoryId, await FormTokenAsync(owner, $"/Events/Edit/{id}"));
		edit["StartDateTime"] = start.ToString("yyyy-MM-ddTHH:mm");
		edit["EndDateTime"] = start.AddHours(2).ToString("yyyy-MM-ddTHH:mm");
		var editedCapacity = pair == "registration-cancel" ? (firstOperationWins ? 2 : 1) : 40;
		edit["Capacity"] = editedCapacity.ToString();

		var organizerToken = await FormTokenAsync(lifecycleOwner, "/Events/Manage");
		var adminToken = await FormTokenAsync(admin, "/Admin/Events");
		var participantToken = await FormTokenAsync(participant, "/Events");
		Task<HttpResponseMessage> Post(HttpClient client, string path, string token) =>
			SendFormAsync(client, path, new() { ["__RequestVerificationToken"] = token });

		Func<Task<HttpResponseMessage>> first = pair == "register"
			? () => Post(participant, $"/Registrations/Register/{id}", participantToken)
			: () => SendFormAsync(owner, $"/Events/Edit/{id}", edit);

		var lifecycleClient = pair == "administrator-cancel" ? admin : lifecycleOwner;
		var lifecycleAction = pair == "administrator-cancel" ? $"/Admin/CancelEvent/{id}?page=2&pageSize=25" : $"/Events/Cancel/{id}";
		Func<Task<HttpResponseMessage>> second = pair switch
		{
			"publish" => () => Post(lifecycleOwner, $"/Events/Publish/{id}", organizerToken),
			"registration-cancel" => () => Post(participant, $"/Registrations/Cancel/{registrationId}", participantToken),
			_ => () => Post(lifecycleClient, lifecycleAction, pair == "administrator-cancel" ? adminToken : organizerToken)
		};

		var firstRequest = (firstOperationWins ? first : second)();
		Task<HttpResponseMessage>? blockedRequest = null;
		using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
		try
		{
			var holder = await gate.Acquired.Task.WaitAsync(timeout.Token);
			blockedRequest = (firstOperationWins ? second : first)();
			var waiter = await gate.Attempted.Task.WaitAsync(timeout.Token);
			Assert.NotEqual(holder, waiter);
			await AssertSqlBlockingAsync(database, holder, waiter, timeout.Token);
		}
		finally
		{
			gate.Release.TrySetResult();
			await firstRequest.WaitAsync(TimeSpan.FromSeconds(30));
			if (blockedRequest is not null)
			{
				await blockedRequest.WaitAsync(TimeSpan.FromSeconds(30));
			}
		}

		var firstResponse = await (firstOperationWins ? firstRequest : blockedRequest!);
		var secondResponse = await (firstOperationWins ? blockedRequest! : firstRequest);
		var firstDestination = Location(firstResponse);
		var secondDestination = Location(secondResponse);
		if (pair == "administrator-cancel")
		{
			var query = QueryHelpers.ParseQuery(secondDestination.Query);
			Assert.Equal("2", query["page"].ToString());
			Assert.Equal("25", query["pageSize"].ToString());
		}

		Assert.Equal(pair == "register" ? (firstOperationWins ? $"/Events/Details/{id}" : "/Events") : "/Events/Manage",
			firstDestination.AbsolutePath);
		Assert.Equal(pair switch
		{
			"registration-cancel" => "/Registrations/Mine",
			"administrator-cancel" => "/Admin/Events",
			_ => "/Events/Manage"
		}, secondDestination.AbsolutePath);

		await using var verify = database.CreateContext();
		var saved = await verify.Events.AsNoTracking().SingleAsync(item => item.Id == id);
		var records = await verify.Registrations.AsNoTracking().Where(item => item.EventId == id).ToListAsync();
		var edited = pair != "register" && (firstOperationWins || pair is "publish" or "registration-cancel");
		var expectedStatus = pair switch
		{
			"publish" => firstOperationWins ? EventStatus.Draft : EventStatus.Published,
			"registration-cancel" => EventStatus.Published,
			"register" => EventStatus.Cancelled,
			_ => firstOperationWins ? EventStatus.Published : EventStatus.Cancelled
		};
		Assert.Equal(expectedStatus, saved.Status);
		Assert.Equal(ownerId, saved.OrganizerId);
		Assert.Equal(categoryId, saved.CategoryId);
		Assert.Equal(edited ? start : new DateTime(2026, 5, 1, 10, 0, 0), saved.StartDateTime);
		Assert.Equal(edited ? editedCapacity : pair == "register" ? 1 : 30, saved.Capacity);
		if (pair == "registration-cancel")
		{
			Assert.Contains(records, item => item.UserId == otherId);
			Assert.Equal(firstOperationWins ? 2 : 1, records.Count);
			Assert.Equal(firstOperationWins, records.Any(item => item.UserId == participantId && item.Id == registrationId));
		}
		else if (firstOperationWins && pair == "register")
		{
			var registration = Assert.Single(records);
			Assert.Equal(participantId, registration.UserId);
		}
		else
		{
			Assert.Empty(records);
		}
		Assert.True(records.Count <= saved.Capacity);
	}

	private static async Task AssertSqlBlockingAsync(
		IsolatedSqlServerDatabase database, int holder, int waiter, CancellationToken cancellationToken)
	{
		await using var sql = new SqlConnection(database.ConnectionString);
		await sql.OpenAsync(cancellationToken);
		await using var query = sql.CreateCommand();
		query.CommandText = "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id = @waiter AND blocking_session_id = @holder AND wait_type LIKE 'LCK[_]%'";
		query.Parameters.AddWithValue("@holder", holder);
		query.Parameters.AddWithValue("@waiter", waiter);
		while ((int)(await query.ExecuteScalarAsync(cancellationToken))! == 0)
		{
			await Task.Delay(50, cancellationToken);
		}
	}

	private sealed class EventLockGate : DbCommandInterceptor
	{
		private int _attempts;
		public TaskCompletionSource<int> Acquired { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
		public TaskCompletionSource<int> Attempted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
		public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

		public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
			DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
			CancellationToken cancellationToken = default)
		{
			if (command.CommandText.Contains("UPDLOCK, HOLDLOCK", StringComparison.Ordinal)
				&& Interlocked.Increment(ref _attempts) == 2)
			{
				Attempted.TrySetResult(((SqlConnection)command.Connection!).ServerProcessId);
			}
			return new ValueTask<InterceptionResult<DbDataReader>>(result);
		}

		public override async ValueTask<DbDataReader> ReaderExecutedAsync(
			DbCommand command, CommandExecutedEventData eventData, DbDataReader result,
			CancellationToken cancellationToken = default)
		{
			if (command.CommandText.Contains("UPDLOCK, HOLDLOCK", StringComparison.Ordinal)
				&& Acquired.TrySetResult(((SqlConnection)command.Connection!).ServerProcessId))
			{
				await Release.Task.WaitAsync(TimeSpan.FromSeconds(25), cancellationToken);
			}
			return result;
		}
	}
}
