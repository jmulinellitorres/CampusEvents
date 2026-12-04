# Campus Events Management System (CEMS)

Course Project #1. The Lesson 05 checkpoint includes a public Event catalog with search, Category filters, pagination and Details; ASP.NET Core Identity accounts; and an Organizer area for creating and editing owned Draft Events.

## Prerequisites

- .NET 10 SDK
- SQL Server Express LocalDB on Windows for Development and the default test fixture
- A trusted ASP.NET Core Development certificate for local HTTPS

## Restore, build, and test

Run from the solution folder:

```powershell
dotnet restore
dotnet tool restore
dotnet build
dotnet test --no-build
```

Tests apply the checked-in migrations to isolated databases and remove those databases at the end. They run independently of the Development connection and classroom credentials. If your instructor authorizes a different SQL Server test instance, set `CEMS_TEST_SQLSERVER` to a connection targeting its `master` catalog, with permissions to create and remove fixture-owned databases.

## Configure Development and apply migrations

Use a dedicated local catalog. Choose a new name for a fresh setup. For an existing Development catalog, confirm the target and take a backup before applying pending migrations.

```powershell
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Integrated Security=True;TrustServerCertificate=True' --project src/CampusEvents
dotnet user-secrets set 'SeedAccounts:Administrator:Email' 'admin@campus.local' --project src/CampusEvents
dotnet user-secrets set 'SeedAccounts:Organizer:Email' 'organizer@campus.local' --project src/CampusEvents
```

Set `SeedAccounts:Administrator:Password` and `SeedAccounts:Organizer:Password` using `dotnet user-secrets set <key> <value> --project src/CampusEvents`. Use distinct local passwords with at least eight characters, including uppercase, lowercase, and a digit. Keep the values in Development user secrets.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet tool run dotnet-ef database update --project src/CampusEvents --startup-project src/CampusEvents
dotnet dev-certs https --trust
dotnet run --project src/CampusEvents --launch-profile https
```

Open the HTTPS URL printed by the application. Use **Events** for the public catalog, **Register** for an ordinary account, or sign in with the configured Organizer credentials to open **Organizer Events**.

The cumulative [RTM](RTM.md) records the lesson checkpoints and verification evidence.
