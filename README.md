# Campus Events Management System (CEMS)

Course Project #1.

CEMS is a server-rendered ASP.NET Core MVC/Razor application
with ASP.NET Core Identity, Entity Framework Core, SQL Server,
project-owned CSS and xUnit regression tests.

## Application features

- Public Event catalog with search, Category filtering,
  pagination and Event Details.
- Account registration, login and logout.
- Participant Event registration, availability and cancellation.
- Organizer Event creation, editing, publication,
  cancellation and eligible Draft deletion.
- Organizer Registration oversight.
- Administrator Event oversight and cancellation.
- Administrator Organizer membership management.
- Administrator Category management.
- Account-request rate limiting.
- Production-safe unexpected-error handling.
- Metadata-only HTTP logging and bounded security-event logging.
- Coordinated SQL Server Event mutations.

## Repository layout

| Path                                   | Purpose                                                  |
| -------------------------------------- | -------------------------------------------------------- |
| CampusEvents.slnx                      | Solution file                                            |
| src/CampusEvents/                      | ASP.NET Core MVC application                             |
| src/CampusEvents/Migrations/           | EF Core database migrations                              |
| tests/CampusEvents.Tests/              | Relational and authenticated HTTP tests                  |
| RTM.md                                 | Cumulative requirements traceability and lesson evidence |
| docs/Project1-Traceability.md          | Project requirements and acceptance record               |
| docs/Production-Readiness.md           | Operational controls and readiness decisions             |
| docs/Operations-SOP.md                 | Release and deployment procedure                         |
| docs/Recovery-and-Incident-Response.md | Recovery runbook and incident playbook                   |
| .github/workflows/                     | GitHub Actions workflows                                 |

## Prerequisites

- Windows with SQL Server Express LocalDB for the default
  Development and relational testing environment.
- .NET 10 SDK.
- A trusted ASP.NET Core Development certificate for local HTTPS.
- Git.

Accepted Lesson 08 tooling baseline:

| Component                     | Version     |
| ----------------------------- | ----------- |
| .NET SDK                      | 10.0.400    |
| Target framework              | net10.0     |
| EF Core and Identity packages | 10.0.13     |
| EF Core tools                 | 10.0.13     |
| SQL Server Express LocalDB    | 17.0.1000.7 |

Use versions compatible with the actual project files and
the checked-in local tool manifest.

Confirm installed versions:

```powershell
dotnet --info
dotnet tool restore
dotnet ef --version
sqllocaldb info MSSQLLocalDB
```

Lesson 09 execution environment and dependency findings are
recorded in the project verification evidence.

## Restore and build

From the solution root:

```powershell
dotnet restore .\CampusEvents.slnx
dotnet tool restore
dotnet build .\CampusEvents.slnx
```

## Development configuration

Use a dedicated local database.

Choose a new database name for a fresh setup. Before applying
migrations to an existing database, confirm its identity and
create an authorized backup.

Configure Development user secrets:

```powershell
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Integrated Security=True;TrustServerCertificate=True' --project src/CampusEvents

dotnet user-secrets set 'SeedAccounts:Administrator:Email' 'admin@campus.local' --project src/CampusEvents

dotnet user-secrets set 'SeedAccounts:Organizer:Email' 'organizer@campus.local' --project src/CampusEvents
```

Set the following keys using Development user secrets:

- SeedAccounts:Administrator:Password
- SeedAccounts:Organizer:Password

Use distinct local passwords with at least eight characters,
including uppercase, lowercase and a digit.

The command format is:

```powershell
dotnet user-secrets set '<key>' '<your-local-password>' --project src/CampusEvents
```

Replace the placeholders locally. Do not commit actual passwords.

If user secrets have not been initialized for the application,
initialize them before setting the required configuration values.

Development seeding is environment-gated. Production deployment
must not use Development seed credentials.

## Application-time configuration

The application uses an explicit application-local wall-clock
schedule supplied through ApplicationTimeProvider.

Configuration key:

```text
ApplicationTime:TimeZoneId
```

The provisional classroom setting is SA Western Standard Time,
preserving the inherited UTC-04 non-DST convention.

The application validates the configured time zone at startup.

Institutional production time-zone and DST policy approval
remain separate operational decisions.

## Database migrations and application startup

From the solution root in PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'

dotnet tool run dotnet-ef migrations list --project src/CampusEvents --startup-project src/CampusEvents

dotnet tool run dotnet-ef database update --project src/CampusEvents --startup-project src/CampusEvents

dotnet dev-certs https --trust

dotnet run --project src/CampusEvents --launch-profile https
```

Open the HTTPS URL printed by the application.

Use Ctrl+C to stop the application.

Do not drop or recreate an existing application database to
resolve a migration problem.

## Application roles

| Actor                       | Access                                                                                       |
| --------------------------- | -------------------------------------------------------------------------------------------- |
| Visitor                     | Public Event catalog, account registration and login                                         |
| Participant                 | Authenticated Event registration and owned Registration cancellation                         |
| Organizer                   | Owned Event management and owned Registration oversight                                      |
| Administrator               | Application-wide Event oversight, Organizer membership and Category management               |
| Organizer and Administrator | Independent role permissions, including the explicit cross-owner Registration read exception |

Organizer mutations remain owner-scoped even for dual-role users.

An Administrator-only account cannot access the Organizer
Registration-detail endpoint.

Organizer membership changes may require a fresh sign-in
before authentication-cookie claims reflect the updated roles.

## Automated tests

From the solution root:

```powershell
dotnet build .\CampusEvents.slnx -c Release

dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build --logger "console;verbosity=normal"
```

The tests use real SQL Server relational databases and
authenticated HTTP requests.

They apply checked-in migrations to GUID-named isolated
databases and remove fixture-owned databases when finished.

Tests run independently of the Development connection and
classroom account credentials.

If the instructor authorizes another SQL Server test instance,
set CEMS_TEST_SQLSERVER to a connection targeting its master
catalog with permission to create and remove fixture-owned
test databases.

Never point test configuration at a live application database.

## Concurrency verification

Event mutations use the shared EventWriteLock protocol.

The authoritative decision occurs inside a SQL Server transaction
using the Event row as the coordination point.

### Final-seat verification

Two complementary procedures are required:

1. Run the relational competing-registration test against
   an isolated Event with one remaining place. Verify that
   only one current Registration is persisted.

2. Conduct a controlled two-session SQL Server lock experiment.
   Hold the Event-row update lock in one authorized test
   transaction, submit a competing registration request,
   observe the blocking relationship, release the first
   transaction and verify the final persisted state.

Use isolated synthetic data and record the actual observations.

Do not treat simultaneous HTTP submission alone as proof
that a particular lock ordering was observed.

The regression suite also covers the applicable ordered
Event Edit, lifecycle mutation and Participant cancellation
interleavings.

## Error handling and account protection

Non-Development unexpected exceptions use the shared generic
Error page with HTTP 500 and a correlation reference.

Expected authorization, validation, ownership and business-rule
refusals retain their established responses.

Account Login and Register POST requests use the account-post
rate-limiting policy.

The laboratory configuration allows five requests per minute
per resolved MVC account action and remote-IP partition.
Equivalent route variations share the same request budget.

Production request budgets and institutional account policies
require separate operational approval.

## Security and diagnostic logging

HTTP logging is restricted to:

- Request method.
- Request path.
- Response status.
- Request duration.

Structured security-event logs contain bounded action,
actor, target, outcome, UTC timestamp and correlation metadata.

Passwords, authentication cookies, form values, participant
rosters and connection-string values must not be committed
or included in retained verification records.

## Quality and verification evidence

Review the cumulative RTM and project traceability record
for actual automated and manual verification results.

Browser compatibility verification must identify the tested
browser names, versions, workflows and observed outcomes.

Accessibility checks cover keyboard operation, focus,
form labels, validation feedback and responsive layouts.

Performance verification must record the specified data
volume, workload, environment and measured results.

Do not interpret planned tests as executed evidence.

## Release publication

From the solution root:

```powershell
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release -o .\artifacts\CampusEvents-Release

tar -cf .\artifacts\CampusEvents-Release.tar -C .\artifacts\CampusEvents-Release .

certutil -hashfile .\artifacts\CampusEvents-Release.tar SHA256
```

Record the source revision, test results, artifact name
and actual SHA-256 digest.

Generated Release output and archives must remain outside
source-control staging.

## Continuous Integration

The [Lesson 09 workflow](.github/workflows/cems-ci.yml) restores, builds, tests with SQL Server and packages a Release ZIP on a Windows runner. CI passed all 115 tests. The intentional failure blocked Release publication, and the restored disposable branch passed all 115 again.

See the [RTM verification record](RTM.md#continuous-integration-verification) and [Release evidence](docs/Project1-Traceability.md#continuous-integration-and-release-evidence).

## Production deployment

**Production application** [https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net)

CampusEvents uses the Lesson 10 hybrid path on Azure for Students. Windows App Service `cems-jmt` in `rg-cems` uses Azure SQL `cemsdb`. The project and CI use .NET 10.

From a fresh checkout, run:

```powershell
git clone https://github.com/jmulinellitorres/CampusEvents.git
cd CampusEvents
dotnet restore
dotnet build --no-restore
dotnet test --no-build --no-restore
```

1. Clone the repository and follow the restore, build and test steps above. Verify the target before applying the reviewed EF migrations through a separately authorized migration identity. Keep the restricted runtime connection in protected App Service settings.
2. Follow the [Operations SOP](docs/Operations-SOP.md#lesson-10-hybrid-deployment-handoff) for the initial manual ZIP deployment and approved one-time Production Administrator initialization. Keep Development seeding disabled in Production.
3. Normal releases on `main` run the reusable Windows LocalDB CI job, verify the same run's ZIP checksum, use OIDC to deploy the ZIP, and smoke-test the live `/Events` endpoint.

[Lesson 10 PR CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47594689188) and the [production deployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) passed. The deployment CI recorded 115 passing tests for `87fbb88059d9ee4441c7fb3c930a6409de0a9265`. The inner Release ZIP independently matched SHA-256 `FC306545834AE075C58126F829A2FB6B67815EBEF11C7E59594B98C3B4C64112`.

See the [Lesson 10 RTM](RTM.md#lesson-10--cloud-deployment-devops-and-midterm-delivery) and [acceptance record](docs/Project1-Traceability.md#lesson-10-hosted-acceptance) for confirmed hosted results and open checks. Keep the live URL available through grading.

The isolated migration release-stop rehearsal and the [production migration, runtime authority, and firewall checks](docs/Operations-SOP.md#verified-production-sql-and-firewall-evidence) passed. The [PR #5 automatic redeployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322) succeeded for `64a927bc389d05265d995f6c3820e11d7916b0a8`. The [pre/post comparison](docs/Recovery-and-Incident-Response.md#pr-5-post-deployment-persistence) verified fixture persistence and existing Administrator access without a fresh sign-in. Hosted pagination, keyboard traversal, dual-role roster access, foreign mutation refusal and Administrator-only restoration passed. Reachable hosted owner-only lifecycle refusals passed. Production application audit delivery is verified for the tested catalog and failed-login requests. Instructor-approved representative performance acceptance remains open. The local representative follow-up recorded both first and repeated requests. [Public demonstration catalog](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net/Events?search=Campus+Discovery+Week&categoryId=3&pageSize=10) · [Production audit verification](docs/Production-Readiness.md#december-6-production-application-audit-verification).

## Project documentation

- [Cumulative Requirements Traceability Matrix](RTM.md)
- [Project traceability and acceptance evidence](docs/Project1-Traceability.md)
- [Production readiness](docs/Production-Readiness.md)
- [Deployment standard operating procedure](docs/Operations-SOP.md)
- [Recovery and incident response](docs/Recovery-and-Incident-Response.md)

### Final Lesson 10 publication audit

[CI passed for the audited PR head](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47606788112) (`4ad62bf5bcba3ff1cd8f7e97909510654bdf71c4`). [Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped. The production audit found the catalog available over HTTPS and all 11 demonstration Events still published. [Consolidated final acceptance](RTM.md#consolidated-final-acceptance).

### Current production revision

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`. The December 6 application audit capture verified HTTP metadata and the failed Login security event. The operator restored the filesystem level to Error. [Consolidated final acceptance](RTM.md#consolidated-final-acceptance).
