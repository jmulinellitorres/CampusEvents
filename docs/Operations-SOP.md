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

Current decision: NO-GO FOR PRODUCTION PROMOTION.

Lesson 09 local verification, Release publication and CI failure-gate evidence are complete. See the [RTM run record](../RTM.md#continuous-integration-verification).

Production host configuration, institutional policy approval,
database authorities and live acceptance remain pending.

Lesson 10 will establish the approved deployment procedure
and record the actual promotion and verification results.
