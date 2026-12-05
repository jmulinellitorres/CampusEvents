using System.Collections.Concurrent;
using System.Net;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public partial class OrganizerEventHttpTests
{
	[Fact]
	public async Task AccountLimiter_SeparatesActionsAndAddresses_AndReplenishes()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var logs = new CapturedLogs();
		using var baseline = CreateHost(database, clock);
		using var host = baseline.WithWebHostBuilder(builder =>
		{
			builder.UseSetting("Testing:AccountRateLimitWindow", "00:00:08");
			builder.ConfigureLogging(logging => ConfigureCapture(logging, logs));
			builder.ConfigureTestServices(services => services.AddSingleton<IStartupFilter, TestClientAddress>());
		});
		var (owner, _) = await AccountsAsync(host);
		var category = await CategoryAsync(database);
		var eventId = await EventAsync(database, category, owner, "Limiter Event", EventStatus.Published);
		using var first = Browser(host);
		using var second = Browser(host);
		first.DefaultRequestHeaders.Add("X-Test-Client", "192.0.2.1");
		second.DefaultRequestHeaders.Add("X-Test-Client", "192.0.2.2");
		first.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.10");
		first.DefaultRequestHeaders.Add("Cookie", "testdisclosure=synthetic-cookie-marker");

		var token = await FormTokenAsync(first, "/Account/Login");
		var failedLogin = new Dictionary<string, string>
		{
			["Email"] = ParticipantEmail,
			["Password"] = "SyntheticSecretMarker-123",
			["__RequestVerificationToken"] = token
		};
		for (var attempt = 0; attempt < 5; attempt++)
		{
			var failure = await SendFormAsync(first, "/Account/Login?marker=synthetic-query-marker", failedLogin);
			Assert.Equal(HttpStatusCode.OK, failure.StatusCode);
			Assert.Contains("Invalid login attempt.", await failure.Content.ReadAsStringAsync());
		}
		first.DefaultRequestHeaders.Remove("X-Forwarded-For");
		first.DefaultRequestHeaders.Add("X-Forwarded-For", "198.51.100.20");
		foreach (var alias in new[] { "/account/login", "/Account/Login/", "/Account/Login/42" })
		{
			var limited = await SendFormAsync(first, alias, failedLogin);
			Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
			Assert.Equal("Too many attempts. Please try again later.", await limited.Content.ReadAsStringAsync());
			Assert.NotNull(limited.Headers.RetryAfter?.Delta);
		}

		Assert.Equal(HttpStatusCode.OK, (await first.GetAsync("/Account/Login")).StatusCode);
		var registerToken = await FormTokenAsync(first, "/Account/Register");
		var registration = new Dictionary<string, string>
		{
			["DisplayName"] = "Synthetic Applicant",
			["Password"] = Password,
			["ConfirmPassword"] = Password,
			["__RequestVerificationToken"] = registerToken
		};
		for (var attempt = 0; attempt < 5; attempt++)
		{
			registration["Email"] = $"allowed-{attempt}@example.test";
			Assert.Equal(HttpStatusCode.Redirect, (await SendFormAsync(first, "/Account/Register", registration)).StatusCode);
		}
		const string rejected = "rejected-lesson09@example.test";
		registration["Email"] = rejected;
		Assert.Equal(HttpStatusCode.TooManyRequests,
			(await SendFormAsync(first, "/Account/Register/", registration)).StatusCode);

		await SignInAsync(second, ParticipantEmail);
		var eventPost = await SendFormAsync(second, $"/Registrations/Register/{eventId}", new()
		{
			["__RequestVerificationToken"] = await FormTokenAsync(second, $"/Events/Details/{eventId}")
		});
		Assert.Equal($"/Events/Details/{eventId}", Location(eventPost).AbsolutePath);
		Assert.Equal(HttpStatusCode.Redirect, (await SendFormAsync(second, "/Account/Logout", new()
		{
			["__RequestVerificationToken"] = await FormTokenAsync(second, "/Registrations/Mine")
		})).StatusCode);
		Assert.Equal(HttpStatusCode.Redirect, (await second.GetAsync("/Participant")).StatusCode);

		await using (var read = database.CreateContext())
		{
			Assert.False(await read.Users.AnyAsync(user => user.Email == rejected));
			var participant = await read.Users.SingleAsync(user => user.Email == ParticipantEmail);
			Assert.Equal(0, participant.AccessFailedCount);
			Assert.Null(participant.LockoutEnd);
			Assert.Equal(1, await read.Registrations.CountAsync(item => item.EventId == eventId));
		}

		var next = (await SendFormAsync(first, "/Account/Login", failedLogin));
		using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(15));
		while (next.StatusCode == HttpStatusCode.TooManyRequests)
		{
			await Task.Delay(200, deadline.Token);
			next = await SendFormAsync(first, "/Account/Login", failedLogin);
		}
		Assert.Equal(HttpStatusCode.OK, next.StatusCode);

		var http = logs.Entries.Where(item => item.Category.EndsWith(".HttpLoggingMiddleware", StringComparison.Ordinal)).ToArray();
		Assert.Contains(http, item => item.Fields.TryGetValue("StatusCode", out var status) && Equals(status, 429));
		Assert.Contains(http, item => item.Fields.TryGetValue("Method", out var method) && Equals(method, "GET"));
		foreach (var entry in http)
		{
			Assert.All(new[] { "Method", "Path", "StatusCode", "Duration" }, field => Assert.Contains(field, entry.Fields.Keys));
		}
		var login = Assert.Single(logs.Entries.Where(item => item.Fields.TryGetValue("Action", out var action) &&
			Equals(action, "Login")).Take(1));
		Assert.Equal("Failed", login.Fields["Outcome"]);
		Assert.Equal(clock.GetUtcNow(), login.Fields["OccurredAtUtc"]);
		Assert.False(string.IsNullOrWhiteSpace(login.Fields["TraceId"]?.ToString()));
		foreach (var marker in new[] { ParticipantEmail, failedLogin["Password"], "synthetic-cookie-marker", "synthetic-query-marker", token })
		{
			Assert.DoesNotContain(marker, string.Join('\n', http.Select(item => item.Message).Append(login.Message)));
		}
	}

	[Theory]
	[InlineData("GET")]
	[InlineData("POST")]
	public async Task UnexpectedFault_UsesNeutralUncachedErrorAndMetadata(string method)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var logs = new CapturedLogs();
		using var baseline = CreateHost(database, FixedClock());
		using var host = baseline.WithWebHostBuilder(builder =>
		{
			builder.ConfigureLogging(logging => ConfigureCapture(logging, logs));
			builder.ConfigureTestServices(services =>
				services.AddControllersWithViews().AddApplicationPart(typeof(Lesson09FaultController).Assembly));
		});
		using var client = Browser(host);
		using var request = new HttpRequestMessage(new HttpMethod(method), "/Lesson09Fault/Throw?marker=synthetic-query-marker");
		var response = await client.SendAsync(request);
		Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
		Assert.True(response.Headers.CacheControl?.NoStore);
		var html = await response.Content.ReadAsStringAsync();
		Assert.Contains("Something went wrong", html);
		Assert.Contains("Return to Events", html);
		Assert.DoesNotContain(Lesson09FaultController.FaultMarker, html);
		var entry = Assert.Single(logs.Entries, item => item.Category.EndsWith(".HttpLoggingMiddleware", StringComparison.Ordinal));
		Assert.Equal(method, entry.Fields["Method"]);
		Assert.Equal("/Lesson09Fault/Throw", entry.Fields["Path"]?.ToString());
		Assert.Equal(500, entry.Fields["StatusCode"]);
		Assert.Contains("Duration", entry.Fields.Keys);
		Assert.DoesNotContain("synthetic-query-marker", entry.Message);
		Assert.DoesNotContain(Lesson09FaultController.FaultMarker, entry.Message);
	}

	[Fact]
	public void ApplicationClock_ConvertsUtcUsingConfiguredZone_AndRejectsDst()
	{
		var clock = FixedClock();
		clock.SetLocalTimeZone(TimeZoneInfo.Utc);
		var app = new ApplicationTimeProvider(clock, TimeZoneInfo.FindSystemTimeZoneById("SA Western Standard Time"));
		Assert.Equal(clock.GetUtcNow(), app.GetUtcNow());
		Assert.Equal(TimeSpan.FromHours(-4), app.GetLocalNow().Offset);
		Assert.Equal(12, app.GetLocalNow().Hour);
		clock.SetUtcNow(new DateTimeOffset(2026, 10, 15, 16, 0, 0, TimeSpan.Zero));
		Assert.Equal(TimeSpan.FromHours(-4), app.GetLocalNow().Offset);
		Assert.Equal(12, app.GetLocalNow().Hour);
		Assert.Throws<InvalidOperationException>(() =>
			new ApplicationTimeProvider(clock, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time")));
	}

	[Theory]
	[InlineData("", typeof(InvalidOperationException))]
	[InlineData("Invalid Lesson 09 Zone", typeof(TimeZoneNotFoundException))]
	[InlineData("Eastern Standard Time", typeof(InvalidOperationException))]
	public void ApplicationStartup_RejectsUnavailableOrDstTimeZone(string configuredZone, Type exceptionType)
	{
		using var baseline = new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactory<Program>();
		using var host = baseline.WithWebHostBuilder(builder => builder.UseEnvironment("Testing")
			.UseSetting("ApplicationTime:TimeZoneId", configuredZone));
		Assert.Throws(exceptionType, () => host.CreateClient());
	}

	[Theory]
	[InlineData(-1, true)]
	[InlineData(0, false)]
	[InlineData(1, false)]
	public async Task ConfiguredApplicationClock_AgreesWithRegistrationControlsAtStart(int secondsFromStart, bool allowed)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		clock.SetLocalTimeZone(TimeZoneInfo.Utc);
		var appClock = new ApplicationTimeProvider(clock, TimeZoneInfo.FindSystemTimeZoneById("SA Western Standard Time"));
		using var baseline = CreateHost(database, clock);
		using var host = baseline.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
		{
			services.RemoveAll<TimeProvider>();
			services.AddSingleton<TimeProvider>(appClock);
		}));
		var (owner, _) = await AccountsAsync(host);
		var id = await EventAsync(database, await CategoryAsync(database), owner, "Boundary Event", EventStatus.Published);
		var eventStart = appClock.GetLocalNow().DateTime.AddSeconds(-secondsFromStart);
		await SetStartAsync(database, id, eventStart);
		using var browser = Browser(host);
		await SignInAsync(browser, ParticipantEmail);
		var details = $"/Events/Details/{id}";
		var html = await browser.GetStringAsync(details);
		Assert.Equal(allowed, html.Contains($"/Registrations/Register/{id}", StringComparison.Ordinal));
		var post = await SendFormAsync(browser, $"/Registrations/Register/{id}", new()
		{
			["__RequestVerificationToken"] = await FormTokenAsync(browser, details)
		});
		Assert.Equal(allowed ? details : "/Events", Location(post).AbsolutePath);
		await using var read = database.CreateContext();
		Assert.Equal(allowed ? 1 : 0, await read.Registrations.CountAsync(item => item.EventId == id));
	}

	[Fact]
	public async Task PrivilegedActions_LogTrustedActorAndOutcomesWithoutRosterDisclosure()
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		var logs = new CapturedLogs();
		using var baseline = CreateHost(database, clock);
		using var host = baseline.WithWebHostBuilder(builder =>
			builder.ConfigureLogging(logging => ConfigureCapture(logging, logs)));
		var (owner, adminId) = await AccountsAsync(host);
		var eventId = await EventAsync(database, await CategoryAsync(database), owner,
			"Restricted Roster Event", EventStatus.Published);
		string participantId;
		await using (var setup = database.CreateContext())
		{
			participantId = await setup.Users.Where(user => user.Email == ParticipantEmail).Select(user => user.Id).SingleAsync();
			setup.Registrations.Add(new Registration { UserId = participantId, EventId = eventId, CreatedAt = clock.GetUtcNow().UtcDateTime });
			await setup.SaveChangesAsync();
		}
		using (var foreign = Browser(host))
		{
			await SignInAsync(foreign, OtherEmail);
			var denied = await foreign.GetAsync($"/Events/Registrations/{eventId}");
			Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
			Assert.DoesNotContain(ParticipantEmail, await denied.Content.ReadAsStringAsync());
		}
		await GrantAdministratorAsync(host, OtherEmail);
		using var admin = Browser(host);
		await SignInAsync(admin, OtherEmail);
		var roster = await admin.GetAsync($"/Events/Registrations/{eventId}");
		Assert.Equal(HttpStatusCode.OK, roster.StatusCode);
		Assert.Contains(ParticipantEmail, await roster.Content.ReadAsStringAsync());
		var token = await FormTokenAsync(admin, "/AdminUsers");
		var fields = new Dictionary<string, string>
		{
			["__RequestVerificationToken"] = token,
			["ActorId"] = "synthetic-forged-actor"
		};
		Assert.Equal("/AdminUsers", Location(await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields)).AbsolutePath);
		await SendFormAsync(admin, $"/AdminUsers/GrantOrganizer/{participantId}", fields);
		await SendFormAsync(admin, $"/AdminUsers/RemoveOrganizer/{participantId}", fields);
		await SendFormAsync(admin, $"/Admin/CancelEvent/{eventId}", fields);
		await SendFormAsync(admin, $"/Admin/CancelEvent/{eventId}", fields);
		await using var read = database.CreateContext();
		Assert.Equal(EventStatus.Cancelled, (await read.Events.SingleAsync(item => item.Id == eventId)).Status);
		Assert.Equal(owner, (await read.Events.SingleAsync(item => item.Id == eventId)).OrganizerId);
		Assert.Single(await read.Registrations.Where(item => item.EventId == eventId).ToListAsync());

		void Verify(string action, string outcome, string actor, string targetType, object targetId)
		{
			var item = Assert.Single(logs.Entries, entry => entry.Fields.TryGetValue("Action", out var value)
				&& Equals(value, action) && Equals(entry.Fields["Outcome"], outcome));
			Assert.Equal(actor, item.Fields["ActorId"]);
			Assert.Equal(targetType, item.Fields["TargetType"]);
			Assert.Equal(targetId, item.Fields["TargetId"]);
			Assert.False(string.IsNullOrWhiteSpace(item.Fields["TraceId"]?.ToString()));
			Assert.Equal(clock.GetUtcNow(), item.Fields["OccurredAtUtc"]);
			foreach (var marker in new[] { ParticipantEmail, Password, token, "synthetic-forged-actor", database.ConnectionString })
			{
				Assert.DoesNotContain(marker, item.Message);
			}
		}

		Verify("OrganizerGrant", "Succeeded", adminId, "User", participantId);
		Verify("OrganizerGrant", "Denied", adminId, "User", participantId);
		Verify("OrganizerRemove", "Succeeded", adminId, "User", participantId);
		Verify("RegistrationOversight", "Succeeded", adminId, "Event", eventId);
		Verify("RegistrationOversight", "Denied", adminId, "Event", eventId);
		Verify("AdministratorCancelEvent", "Succeeded", adminId, "Event", eventId);
		Verify("AdministratorCancelEvent", "Denied", adminId, "Event", eventId);
	}

	[Theory]
	[InlineData("empty", 5)]
	[InlineData("partial", 5)]
	[InlineData("unrelated", 6)]
	public async Task SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData(string scenario, int total)
	{
		await using var database = await IsolatedSqlServerDatabase.CreateAsync();
		var clock = FixedClock();
		if (scenario == "partial")
		{
			await using var setup = database.CreateContext();
			await DbInitializer.SeedAsync(setup, clock);
			var library = await setup.Events.SingleAsync(item => item.Title == "Library Research Night");
			library.Location = "Retained location";
			setup.Events.RemoveRange(setup.Events.Where(item => item.Id != library.Id));
			setup.Categories.RemoveRange(setup.Categories.Where(category => category.Name != "Academic"));
			await setup.SaveChangesAsync();
		}
		if (scenario == "unrelated")
		{
			using var host = CreateHost(database, clock);
			var (owner, _) = await AccountsAsync(host);
			await EventAsync(database, await CategoryAsync(database), owner, "Library Research Night", EventStatus.Draft);
		}
		for (var attempt = 0; attempt < 2; attempt++)
		{
			await using var seed = database.CreateContext();
			await DbInitializer.SeedAsync(seed, clock);
		}
		await using var read = database.CreateContext();
		Assert.Equal(new[] { "Academic", "Career", "Social" },
			await read.Categories.OrderBy(category => category.Name).Select(category => category.Name).ToArrayAsync());
		Assert.Equal(total, await read.Events.CountAsync());
		var sample = await read.Events.Where(item => item.OrganizerId == "seed-organizer-001").ToListAsync();
		Assert.Equal(5, sample.Count);
		Assert.Equal(5, sample.Select(item => item.Title).Distinct().Count());
		Assert.Equal(scenario == "partial" ? "Retained location" : "Main Library, Room 204",
			sample.Single(item => item.Title == "Library Research Night").Location);
		if (scenario == "unrelated")
		{
			Assert.True(await read.Events.AnyAsync(item => item.OrganizerId != "seed-organizer-001"
				&& item.Title == "Library Research Night" && item.Status == EventStatus.Draft));
		}
	}

	private static void ConfigureCapture(ILoggingBuilder logging, CapturedLogs logs)
	{
		logging.AddProvider(logs);
		logging.AddFilter<CapturedLogs>("Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware", LogLevel.Information);
		logging.AddFilter<CapturedLogs>("CampusEvents.Controllers", LogLevel.Information);
	}

	private sealed class TestClientAddress : IStartupFilter
	{
		public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next) => app =>
		{
			app.Use(async (context, run) =>
			{
				if (IPAddress.TryParse(context.Request.Headers["X-Test-Client"], out var address))
				{
					context.Connection.RemoteIpAddress = address;
				}
				await run(context);
			});
			next(app);
		};
	}

	private sealed class CapturedLogs : ILoggerProvider
	{
		public ConcurrentQueue<Entry> Entries { get; } = new();
		public ILogger CreateLogger(string categoryName) => new Capture(categoryName, Entries);
		public void Dispose() { }

		public sealed record Entry(string Category, string Message, Dictionary<string, object?> Fields);

		private sealed class Capture(string category, ConcurrentQueue<Entry> entries) : ILogger
		{
			public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
			public bool IsEnabled(LogLevel level) => level >= LogLevel.Information;
			public void Log<TState>(LogLevel level, EventId id, TState state, Exception? exception,
				Func<TState, Exception?, string> formatter)
			{
				if (state is IEnumerable<KeyValuePair<string, object?>> fields)
				{
					entries.Enqueue(new Entry(category, formatter(state, exception), fields.ToDictionary()));
				}
			}
		}
	}
}

public sealed class Lesson09FaultController : Controller
{
	internal const string FaultMarker = "synthetic-internal-fault-marker";

	public IActionResult Throw() => throw new InvalidOperationException(FaultMarker);
}
