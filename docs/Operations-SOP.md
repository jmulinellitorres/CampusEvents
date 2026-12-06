# CEMS — Deployment Standard Operating Procedure

## Purpose

This procedure governs the preparation, approval, promotion,
verification and recovery of a CEMS Release artifact.

The application maintainer, deployment operator, database
administrator and designated security authorities must review
the applicable controls before production promotion.

## Supporting records

- [Requirements and acceptance evidence](Project1-Traceability.md)
- [Production readiness](Production-Readiness.md)
- [Recovery and incident response](Recovery-and-Incident-Response.md)
- [Cumulative RTM](../RTM.md)

## Deployment stages

| Stage     | Operator action                                                                                             | Required handoff information                                               |
| --------- | ----------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------- |
| Approve   | Confirm change owner, reviewer, target and deployment window                                                | Approval, release commit and artifact SHA-256                              |
| Preflight | Confirm SQL target identity, migration state, protected configuration, service principal and recovery point | Configuration and privilege references, backup decision and recovery owner |
| Change    | Apply reviewed migrations with the deployment principal and promote the approved Release artifact           | Ordered steps, commands, environment and change record                     |
| Verify    | Check startup, public catalog, Organizer and Participant workflows, role permissions and persisted records  | Smoke-test outcomes, schema version and correlation identifiers            |
| Respond   | Decide rollback, redeployment, recovery or escalation when promotion fails                                  | Trigger, responsible operator, preserved evidence and communications       |

## 1. Approve the release

Responsible owners:

- Application maintainer.
- Release reviewer.
- Deployment operator.
- Database administrator.
- Security and data/privacy authorities where applicable.

Confirm:

1. The source revision is identified.
2. Required automated tests have executed successfully.
3. Manual regression results are recorded.
4. Dependency advisories have been reviewed.
5. The Release artifact is associated with its source revision.
6. The artifact SHA-256 digest is recorded.
7. The intended deployment environment is approved.
8. Outstanding operational risks have documented decisions.

Do not approve a release solely because the application builds.

## 2. Prepare the Release artifact

From the repository root:

```cmd
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx -c Release --no-restore
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj -c Release --no-build
```

Stop release preparation if a required test fails.

Publish the reviewed application:

```cmd
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release -o .\artifacts\CampusEvents-Release
```

Package the published output:

```cmd
tar -cf .\artifacts\CampusEvents-Release.tar -C .\artifacts\CampusEvents-Release .
certutil -hashfile .\artifacts\CampusEvents-Release.tar SHA256
```

Record the source revision, build environment, test results,
artifact name and actual SHA-256 digest.

Generated deployment files and archives must not be committed.

## 3. Preflight verification

Before production deployment, verify:

- Approved host and deployment target.
- Expected application runtime and framework.
- Source revision and artifact checksum.
- Correct SQL Server instance and database identity.
- Current EF Core migration history.
- Reviewed pending migrations.
- Separate runtime and migration SQL principals.
- Least-privilege application process identity.
- Protected connection-string configuration.
- Absence of Development seed credentials.
- Approved application time-zone policy.
- TLS, HSTS and trusted proxy configuration.
- Persistent and protected Data Protection key storage.
- Approved cookie and session policy.
- Restricted diagnostic logging destination.
- Recent recovery point and authorized recovery operator.
- Application and database compatibility.

The application runtime principal must not be substituted for
the migration or SQL Server administration principal.

The production database must not be recreated to resolve
a migration or configuration problem.

## 4. Apply the approved change

This stage is performed during the approved Lesson 10 deployment.

1. Confirm the authorized target environment.
2. Confirm the recovery point and change approval.
3. Apply reviewed migrations using the deployment SQL principal.
4. Verify migration completion and database integrity.
5. Verify the approved Release artifact checksum.
6. Promote the identified Release artifact.
7. Supply protected production configuration.
8. Start or restart the application using the approved host procedure.
9. Preserve sanitized deployment evidence.

Required application configuration:

- ASPNETCORE_ENVIRONMENT=Production
- ConnectionStrings\_\_DefaultConnection
- ApplicationTime\_\_TimeZoneId

Secret values must be supplied through protected host configuration.

Do not enable Development seeding on the production host.

## 5. Verify the deployment

| Verification              | Expected result                                           |
| ------------------------- | --------------------------------------------------------- |
| Application startup       | Application starts with approved configuration            |
| HTTPS access              | Approved TLS boundary operates correctly                  |
| Public catalog            | Published upcoming Events are available                   |
| Search and pagination     | Filters and bounded page sizes remain correct             |
| Account authentication    | Approved accounts can authenticate                        |
| Participant workflows     | Registration and owned cancellation work correctly        |
| Organizer workflows       | Ownership and lifecycle restrictions remain enforced      |
| Administrator workflows   | Authorized oversight and role-management operations work  |
| Registration oversight    | Owner and dual-role boundaries remain enforced            |
| Database persistence      | Approved writes remain persisted                          |
| Migration history         | Expected migrations are applied                           |
| Session persistence       | Approved authentication behavior survives restart         |
| Unexpected error response | Generic error boundary remains effective                  |
| Diagnostic logging        | Restricted metadata is available without sensitive values |

Use synthetic or explicitly approved verification data.

Record actual HTTP responses, database observations, artifact identity
and applicable correlation identifiers.

A successful local test does not establish a successful cloud deployment.

## 6. Rollback, recovery and escalation

Stop promotion or initiate incident review if:

- Required tests fail.
- The artifact checksum differs.
- The database target is incorrect.
- Migration application fails.
- Application startup fails.
- Authorization boundaries fail.
- Persisted data is inconsistent.
- Required operational controls are unapproved.

Where the database remains compatible, the deployment operator may
redeploy a previously approved application artifact.

Application rollback does not automatically reverse database changes
or recover deleted records.

The DBA and deployment operator must approve any database recovery
or migration reversal.

Follow Recovery-and-Incident-Response.md for diagnosis,
isolated recovery and security escalation.

## 7. Release handoff record

| Item                                       | Recorded value                           |
| ------------------------------------------ | ---------------------------------------- |
| Accepted inherited baseline                | acac1c6659912e0eda9f6fcd0419421505591dec |
| Lesson 09 Release source revision | Local TAR: accepted Lesson 08 parent plus verified, then-uncommitted Lesson 09 changes. CI provenance is recorded below. |
| Release build result | Local Release build succeeded with 0 warnings and 0 errors. |
| Automated test result | Local Release: 115 passed, 0 failed, 0 skipped. |
| Local Release archive | `CampusEvents-Release.tar` (83,900,928 bytes) |
| Local archive SHA-256 | `500b4dc946967d627e75f12a6094aa653e05d0fd34b72957ad1c3fe47eb06740` |
| CI workflow URL | [Initial success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47474540421), [Intentional failure](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47476390411), [Restored success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47477687069) |
| CI source commit | `d44b4f8df4f1793c4c2741662ecd15ae5efdeb80`; PR #1 synthetic build revision `1945b23392379534bd3ceb746dc62807a9f346cc`. Restored PR #2 source `d490302e38e40dfc05c0f0febc8e90153122bec2`, build `5be091b8ee28a67b974d08cb8ac195b10aa41d3f`. |
| CI test result | Initial and restored runs each passed 115, with 0 failed and 0 skipped. TRX retained. |
| CI Release artifact | `cems-release-1945b23392379534bd3ceb746dc62807a9f346cc` and `cems-release-5be091b8ee28a67b974d08cb8ac195b10aa41d3f`; both contain `cems-release.zip`. |
| CI Release ZIP SHA-256 | Initial `E52D9EA654F53F5DE0C9C74B57CBA1ABEEBF7B2FB0E8944FCCDB077FEF56D3FC` (downloaded ZIP independently matched). Restored `6A62D562FE6814869BDB0976DE53E925925876FD55CDCE8F402DCDF0D14F1A44` (CI log). |
| CI failure-gate evidence | PR #2 source `77836ec9aaea4f90e9339050106e7cf514d968b7`: 115 passed, 1 intentional failure, exit 1, TRX retained, zero Release artifacts. Restoration passed with zero tracked-file differences from the implementation branch. Keep the disposable commits separate. |
| Approved hosting environment               | Pending                                  |
| Production application URL                 | Pending Lesson 10                        |
| Production database identity               | Pending                                  |
| Migration authority                        | Pending                                  |
| Runtime authority                          | Pending                                  |
| Recovery owner and approved recovery point | Pending                                  |
| Deployment operator                        | Pending                                  |
| Production smoke verification              | NOT EXECUTED                             |

The local TAR archive and CI ZIP archive are separate artifacts
and require separate SHA-256 digests.

## 8. Go/no-go decision

Lesson 09 checkpoint decision: NO-GO FOR PRODUCTION PROMOTION. The later Lesson 10 publication supersedes this decision for the deployed revision. See the [final publication record](#final-publication-record).

Lesson 09 local verification, Release publication and CI failure-gate evidence are complete. See the [RTM run record](../RTM.md#continuous-integration-verification).

Production host configuration, institutional policy approval,
database authorities and live acceptance remain pending.

Lesson 10 will establish the approved deployment procedure
and record the actual promotion and verification results.

## Lesson 10 hybrid deployment handoff

This handoff supplements the historical Lesson 09 record.

| Item | Recorded evidence |
|---|---|
| Target | Azure for Students, `rg-cems`, Windows App Service `cems-jmt`, Azure SQL `cemsdb`. [Exact production URL](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net). Approved cost, exact plan record and recovery owner are open in this evidence set. |
| Selected path | Operator-reported manual ZIP deployment followed by GitHub Actions on `main`. Authorized schema migration is separate from the restricted SQL runtime identity and application deployment. |
| Source and local tests | Implementation `28f026d`. Deployed `87fbb88059d9ee4441c7fb3c930a6409de0a9265`. Corrected build 0 warnings / 0 errors, 115/115 local regressions and 13/13 bootstrap checks. |
| CI/CD | [PR CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47594689188) and [main deploy](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) passed. Windows LocalDB CI recorded 115/115. ZIP checksum, OIDC login, ZIP deployment and live HTTPS smoke all passed. Deploy completed December 5, 2026 at 22:10:44 UTC−04:00. |
| Gate | [Intentional PR failure](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47597219288) retained test evidence and skipped Release packaging/upload. [Restored CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47598198106) passed. No deliberately failing deployment was run on main. |
| Artifact | GitHub artifact `15964824148` in the [initial deployment run](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447). GitHub sign-in is required to download. The independently downloaded inner `cems-release.zip` matched SHA-256 `FC306545834AE075C58126F829A2FB6B67815EBEF11C7E59594B98C3B4C64112`. The GitHub wrapper SHA-256 was `7c5849703d10fd33d38344e0d659cbf7d2809971ac532bef2b6867d1cef57b98`. |
| Production migration history | PASS. Operator-verified production history contains all four expected migrations, each with EF Core 10.0.13. See the detailed evidence below. |
| Production runtime authority | PASS. Operator-verified `cems_runtime` membership is limited to `db_datareader` and `db_datawriter`. Effective permissions confirmed required DML and denied the three sampled DDL permissions. Hosted account, Category, Event, and Registration operations established positive runtime DML. |
| Firewall cleanup | PASS. The operator removed the temporary Query Editor client rule. Azure CLI confirmed only the two App Service rules remain, and the hosted Events catalog continued working. Azure Activity Log also recorded deletion of the earlier client-IP rule on December 5 at 20:41:29 UTC−04:00. |
| Migration failure stop | PASS in isolated LocalDB. Real uniqueness migration failed on duplicate Category data, exit 1, migration history absent, downstream local sentinel skipped. Correcting the duplicate yielded exit 0, one history row and one sentinel invocation. The database was removed. No Azure deployment was invoked. |
| Host acceptance | Live smoke passed. See the [hosted RTM](../RTM.md#lesson-10--cloud-deployment-devops-and-midterm-delivery) for executed functional results and remaining checks. |
| Restart | Pre-restart baseline captured and deployment idle. Write activity could not be independently confirmed because the authorized SQL activity login returned 18456. Restart and post-restart tests were NOT EXECUTED. |
| Documentation redeployment | PASS. [Automatic run 47604992322](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322) succeeded for `64a927bc389d05265d995f6c3820e11d7916b0a8`. CI passed 115 tests, and ZIP checksum, OIDC deployment and live HTTPS smoke passed. CI recorded inner Release ZIP SHA-256 `A89FB17DF25054F43E2CCAC832C22E1F2A43336075933E9D8F457B6C9EBA4D28`. |
| Post-redeployment data and session | PASS. The saved browser profile reached `/Admin` with HTTP 200 and the Administrator role before any fresh sign-in. The fixture digest matched. Event 4 kept its owner, Published status, capacity 2, one current registration and one remaining place. [Post-deployment record](Recovery-and-Incident-Response.md#pr-5-post-deployment-persistence). |
| Populated public demo catalog | PASS. Eleven retained Events 24–34 in Campus Engagement, Category 3. Size 10 showed 10 and 1 rows. All four page controls were activated by keyboard with criteria retained. Sizes 25 and 50 each showed all 11. [Demonstration catalog](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net/Events?search=Campus+Discovery+Week&categoryId=3&pageSize=10). |
| Hosted dual-role follow-up | PASS. With an authorized temporary Organizer grant on the original Administrator, a fresh dual-role session could read the foreign Event 4 roster. Four foreign Organizer mutations returned 404 and the Event details digest matched. The grant was removed and a fresh session restored Administrator-only access. |
| Hosted logging and key storage | Read-only Azure inspection completed. The Windows event log was classified in aggregate. Application filesystem logging is Error and the application log directory returned 404. The Data Protection directory returned 200 and contained one key file by metadata. [Inspection scope and status](Production-Readiness.md#december-6-app-service-logging-and-key-storage). |
| Application audit capture | PARTIAL. After explicit authorization, the filesystem threshold was temporarily changed from Error to Information. A catalog request and controlled fictional login failure were exercised. Five SCM probes still returned 404 with no application files. Error was restored and checked against the baseline along with the other sampled logging flags. [Capture and minimum configuration](Production-Readiness.md#production-application-audit-logging-diagnosis). |
| UC-005 owner-only refusals | PASS for reachable hosted flows. Nonfuture publication, wrong-state cancellation/deletion, Cancelled edit and republication, and a positive capacity below two current registrations were refused. Started Event 35 remained Published without registrations. Event 36 was Cancelled after both registrations were removed, and Draft 37 was deleted. The Organizer grant was removed and the demonstration Events were preserved. |

For the next authorized restart or redeployment, establish a clear deployment and write window, capture the redacted fixture baseline, compare a previously persisted Event and Registration afterward, and record sanitized startup/deployment logs and Data Protection/session behavior.

The [final documentation redeployment baseline](Recovery-and-Incident-Response.md#final-documentation-redeployment-baseline) was captured in a privately authenticated session. Check that same session before a fresh login. The initial release-stop check and positive control used a local sentinel in place of the deployment step.

### Verified production SQL and firewall evidence

The production operator confirmed these rows in `cemsdb` migration history. Each row recorded EF Core version `10.0.13`.

| Migration ID | EF Core |
|---|---|
| `20261204173508_InitialCemsCatalog` | `10.0.13` |
| `20261204204059_AddIdentityAuthentication` | `10.0.13` |
| `20261205002308_AddParticipantRegistrations` | `10.0.13` |
| `20261205014300_EnforceCategoryNameUniqueness` | `10.0.13` |

The operator verified that `cems_runtime` belongs to exactly `db_datareader` and `db_datawriter`. Under `EXECUTE AS USER`, `HAS_PERMS_BY_NAME` returned the following effective permission values.

| Permission | Value |
|---|---:|
| SELECT | 1 |
| INSERT | 1 |
| UPDATE | 1 |
| DELETE | 1 |
| CREATE TABLE | 0 |
| ALTER TABLE | 0 |
| ALTER SCHEMA | 0 |

Azure CLI confirmed that only the following firewall rules remained after temporary Query Editor access was removed. The hosted Events catalog continued working.

| Rule | Address |
|---|---|
| `CEMS-WebApp-01` | `68.221.224.254` |
| `CEMS-WebApp-02` | `68.221.89.1` |

The earlier read-only review had observed the Query Editor client rule and received SQL login error 18456 on the separate write-activity preflight. The operator evidence closes the migration, runtime permission, and firewall checks. The prior manual restart remains NOT EXECUTED. The later automatic deployment supplied the separate successful post-redeployment comparison.

### Reproduce the hybrid release

Use the tested `cems-release.zip` produced by the approved CI revision. Extract it and `cems-release.sha256` from the workflow artifact. From the directory containing the extracted ZIP, compare its SHA-256 with the recorded value before an authorized manual deployment.

```powershell
certutil -hashfile .\cems-release.zip SHA256
az webapp deploy --subscription "Azure for Students" --resource-group rg-cems --name cems-jmt --src-path .\cems-release.zip --type zip
```

Apply reviewed migrations separately under the authorized SQL migrator. Stop the release if migration fails. The bootstrap command is `dotnet CampusEvents.dll --bootstrap-admin` from the published app directory with approved Production configuration, in an interactive terminal. Use it only for first initialization. The existing production Administrator is already initialized. Normal `main` releases use the OIDC workflow and its hosted smoke check.

### Final read-only production cleanup audit

Azure CLI returned exactly the two singleton SQL server rules listed above. The SQL public endpoint is enabled for this allowlist. No temporary client rule or `0.0.0.0` Allow Azure services rule was present. The live HTTPS catalog returned 200 and the filtered set matched all 11 demonstration Event IDs 24–34. The earlier operator evidence is the basis for the restricted runtime role and effective DML/DDL results.

App Service logging readback confirmed filesystem Error, blob Off, web server HTTP sinks off, detailed errors off and failed request tracing off. The App Service plan is Free F1. The SQL database still showed free-limit enforcement with the AutoPause exhaustion behavior. The final audit made no platform or database changes. [Application logging evidence](Production-Readiness.md#final-free-tier-logging-audit).

### Final publication record

[Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped.

See [consolidated final acceptance](../RTM.md#consolidated-final-acceptance) for the outstanding capture and timing evidence.

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`. The operator temporarily raised application filesystem logging to Information, verified delivery for a catalog search and failed Login, and restored Error. This supersedes the earlier unsuccessful capture in the hybrid handoff. [Production capture and restoration evidence](Production-Readiness.md#december-6-production-application-audit-verification).
