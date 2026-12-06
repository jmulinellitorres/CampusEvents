using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.HttpLogging;
using System.Threading.RateLimiting;

var bootstrapAdministrator = args.Contains(
		"--bootstrap-admin",
		StringComparer.Ordinal);

var applicationArgs = args
		.Where(argument => argument != "--bootstrap-admin")
		.ToArray();

var builder = WebApplication.CreateBuilder(applicationArgs);
builder.Logging.AddAzureWebAppDiagnostics();

builder.Services.AddControllersWithViews();

var timeZoneId = builder.Configuration["ApplicationTime:TimeZoneId"];

if (string.IsNullOrWhiteSpace(timeZoneId))
{
	throw new InvalidOperationException(
			"ApplicationTime:TimeZoneId must be configured.");
}

var applicationTimeZone =
		TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);

builder.Services.AddSingleton<TimeProvider>(
		new ApplicationTimeProvider(
				TimeProvider.System,
				applicationTimeZone));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
		?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(
		options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
	options.User.RequireUniqueEmail = true;
	options.Password.RequiredLength = 8;
	options.Password.RequireDigit = true;
	options.Password.RequireLowercase = true;
	options.Password.RequireUppercase = true;
	options.Password.RequireNonAlphanumeric = false;
	options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
	options.LoginPath = "/Account/Login";
	options.AccessDeniedPath = "/Account/AccessDenied";
});

builder.Services.AddScoped<RegistrationService>();

var accountWindow = builder.Environment.IsEnvironment("Testing")
		? builder.Configuration.GetValue("Testing:AccountRateLimitWindow", TimeSpan.FromMinutes(1))
		: TimeSpan.FromMinutes(1);

builder.Services.AddRateLimiter(options =>
{
	options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

	options.AddPolicy("account-post", context =>
			RateLimitPartition.GetFixedWindowLimiter(
					// Equivalent URLs for the same MVC action share a single budget.
					partitionKey: (context.Request.RouteValues["action"]?.ToString()?.ToUpperInvariant(),
							context.Connection.RemoteIpAddress),
					factory: _ => new FixedWindowRateLimiterOptions
					{
						PermitLimit = 5,
						Window = accountWindow,
						QueueLimit = 0,
						AutoReplenishment = true
					}));

	options.OnRejected = async (context, cancellationToken) =>
	{
		context.HttpContext.Response.StatusCode =
					StatusCodes.Status429TooManyRequests;

		if (context.Lease.TryGetMetadata(
					MetadataName.RetryAfter,
					out var retryAfter))
		{
			context.HttpContext.Response.Headers["Retry-After"] =
						Math.Max(
								1,
								(int)Math.Ceiling(retryAfter.TotalSeconds))
								.ToString();
		}

		await context.HttpContext.Response.WriteAsync(
					"Too many attempts. Please try again later.",
					cancellationToken);
	};
});

builder.Services.AddHttpLogging(options =>
{
	options.LoggingFields =
			HttpLoggingFields.RequestMethod |
			HttpLoggingFields.RequestPath |
			HttpLoggingFields.ResponseStatusCode |
			HttpLoggingFields.Duration;

	options.CombineLogs = true;
});

var app = builder.Build();

if (bootstrapAdministrator)
{
	if (!app.Environment.IsProduction())
	{
		Console.Error.WriteLine(
				"Administrator bootstrap requires the Production environment.");

		Environment.ExitCode = 1;
	}
	else
	{
		Environment.ExitCode =
				await AdministratorBootstrap.RunAsync(app.Services);
	}

	await app.DisposeAsync();
	return;
}

app.UseHttpLogging();

if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Home/Error");
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
		name: "default",
		pattern: "{controller=Home}/{action=Index}/{id?}")
		.WithStaticAssets();

if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();

	var services = scope.ServiceProvider;

	var context =
			services.GetRequiredService<ApplicationDbContext>();

	await DbInitializer.SeedAsync(
			context,
			services.GetRequiredService<TimeProvider>());

	await IdentitySeedData.SeedAsync(
			services,
			builder.Configuration);
}

app.Run();

// Allows the existing integration-test project to host the real application.
public partial class Program { }
