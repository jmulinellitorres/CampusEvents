# CEMS — Production Readiness

## Purpose

This document records operational controls, responsible owners,
observed verification evidence and outstanding production-readiness
decisions separately from SRS requirement and acceptance records.

The SRS traceability record is maintained in
[Project1-Traceability.md](Project1-Traceability.md).

## Operational control status legend

- VERIFIED
- NOT VERIFIED
- INCONCLUSIVE
- NOT APPLICABLE
- BLOCKED—HOST NOT SPECIFIED
- BLOCKED—POLICY UNDECIDED

## Operational control register

| Control ID | Owner | Environment and artifact | Check / observation | Status | Decision or next action |
| --- | --- | --- | --- | --- | --- |
| OPS-ACCOUNT | Application maintainer | Local HTTP tests | Five POSTs per minute per resolved MVC action/IP, 429, Retry-After, replenishment and unchanged lockout behavior | VERIFIED locally | Approve production traffic policy. |
| OPS-HTTP-LOG | Application/host operator | Local restricted sink | 200/429/500 carried method, path, final status and duration. Sensitive values were excluded. | VERIFIED locally | Approve production sink, access and retention. |
| OPS-PRIV | Deployment operator / DBA / security owner | Local scoped database user and role probes | Read 500 Event rows, updated one then rolled back, and denied CREATE TABLE with 262. Dual-role reads preserved mutation ownership checks. | BLOCKED—HOST NOT SPECIFIED | Establish independent production authorities. |
| OPS-SQL | Deployment operator / DBA | LocalDB and privilege matrix | Scoped local permission checks passed. | BLOCKED—HOST NOT SPECIFIED | Verify runtime and migration principals. |
| OPS-SECRETS | Host security owner | Development user secrets and tracked inputs | Local configuration and repository inspection completed. | BLOCKED—HOST NOT SPECIFIED | Verify production secret custody, TLS, proxy trust and protected keys. |
| OPS-SUPPLY | Release maintainer | NuGet.org and Release evidence | No direct/transitive advisories reported. TAR and CI ZIP digests recorded. | VERIFIED for Lesson 09 | Repeat checks for deployment. |
| OPS-RECOVERY | Backup operator | Isolated LocalDB source and restore target | COPY_ONLY/CHECKSUM backup, VERIFYONLY and separate restore passed. | VERIFIED locally | Approve production backup and recovery policy. |


## Environment and configuration inventory

The inherited application targets net10.0 and uses ASP.NET Core MVC,
Identity, EF Core SQL Server and SQL Server LocalDB for Development.

Lesson 09 verified .NET SDK 10.0.400, runtime 10.0.11, EF Core and Identity 10.0.13, and SQL Server LocalDB 17.0.1000.7.

| Configuration or asset                   | Development source                     | Production owner or source                        | Required review                                                         |
| ---------------------------------------- | -------------------------------------- | ------------------------------------------------- | ----------------------------------------------------------------------- |
| ConnectionStrings:DefaultConnection      | Development user secrets               | Hosting secret store or approved managed identity | Correct database target, encrypted transport and least-privilege access |
| SeedAccounts:\*                          | Development-only user secrets          | No Development seed credentials deployed          | Confirm environment-gated seeding                                       |
| ASPNETCORE_ENVIRONMENT                   | Local launch profile                   | Host deployment configuration                     | Confirm Production middleware and generic error behavior                |
| Application time-zone identifier         | Approved application time-zone policy  | Host configuration and policy owner               | Consistent schedule interpretation and DST policy                       |
| Identity application cookie              | Existing Identity cookie configuration | Application and deployment owner                  | Secure transport, HttpOnly, SameSite, lifetime and renewal              |
| ASP.NET Core Data Protection key ring    | Local developer profile                | Protected persistent storage and key custodian    | Restart persistence, encryption and instance sharing                    |
| Proxy, TLS, ports and SQL network access | Local Development host                 | Infrastructure operator                           | Trusted forwarding, encrypted traffic and restricted SQL access         |
| HTTP diagnostic logging                  | Development logging configuration      | Restricted host logging provider                  | Metadata allowlist, authorized readers and approved retention           |

Production credential values must not be stored in tracked source
files or verification records.

## Database and application privilege matrix

| Authority                               | CEMS responsibility                                                                              | Privileges that belong elsewhere                                      |
| --------------------------------------- | ------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------- |
| Application runtime SQL principal       | Execute normal EF Core and Identity queries and writes                                           | Server administration, schema migration, unrestricted db_owner and sa |
| Migration/deployment SQL principal      | Apply reviewed EF Core migrations during authorized releases                                     | Everyday web request processing                                       |
| SQL Server instance administrator / DBA | Manage the instance, provision accounts, coordinate backup and restore                           | Automatic use as the application's connection identity                |
| Identity/security authority             | Approve privileged-user provisioning and role governance when independent separation is required | Automatic equivalence with CEMS Organizer or Administrator            |
| Data/privacy owner                      | Approve registration information access, retention, disclosure and incident decisions            | Authority merely because a person knows the database password         |

The CEMS Administrator Identity role is not equivalent to SQL Server
sysadmin, sa or database ownership.

Production runtime privileges must be verified through actual CEMS
requests, including account operations, Category changes, Event
queries and Registration writes.

Schema migration credentials must remain under deployment authority
rather than being included in normal application configuration.

LocalDB access does not establish production least-privilege compliance.

Production principal separation remains BLOCKED—HOST NOT SPECIFIED.

## Account abuse prevention and authentication policy

The application defines the account-post rate-limiting policy.

Laboratory settings:

- Permit limit: 5.
- Fixed window: 1 minute.
- Queue limit: 0.
- Automatic replenishment enabled.
- Partition: resolved MVC account action and remote IP address.
- Rejection status: HTTP 429.
- Retry-After header when supported by the limiter lease.

The policy applies to Account Login and Register POST actions.

Account GET actions, Logout and Participant Event registration retain
their inherited contracts.

Identity PasswordSignInAsync retains lockoutOnFailure: false.
Failed password attempts do not enable account-targeted lockout
through this sign-in call.

The inherited generic invalid-login response remains unchanged.

Shared campus networks and unresolved remote addresses may share
a request budget. A multi-instance deployment requires a separate
decision about distributed or upstream enforcement.

Production request limits, lockout thresholds, MFA, account recovery
and institutional identity policy require an approved decision.

Local verification: Allowed, exhausted and replenished POSTs verified. Route aliases shared a budget. Rejected Register wrote no user row.
Production policy: BLOCKED—POLICY UNDECIDED.

## HTTP request logging boundary

The HTTP logging middleware uses an explicit metadata allowlist:

- Request method.
- Request path.
- Final response status code.
- Request duration.

Combined request/response logging is enabled.

The selected fields exclude query strings, request and response
headers, cookies, tokens, request and response bodies and form values.

Request paths may contain resource identifiers and therefore remain
restricted operational data.

The Development logging category is:

Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware

The category is configured at Information level.

Required verification:

- Successful public GET.
- Rate-limited account POST returning HTTP 429.
- Handled unexpected fault returning HTTP 500.
- Exclusion of representative sensitive values.

Production logging destination, authorized readers, retention and
access controls remain subject to host and operator approval.

Local verification: 200/429/500 metadata and sensitive-value exclusions verified. Host sink and retention pending.
Production logging policy: BLOCKED—POLICY UNDECIDED.

## Authentication cookies and Data Protection

Identity authentication cookies and password hashes serve different
security purposes.

The production session policy must address:

- HTTPS-only cookie transport.
- HttpOnly protection.
- Appropriate SameSite behavior.
- Approved expiration and renewal rules.
- Persistent and protected Data Protection key-ring storage.
- Encryption of stored keys.
- Restricted service identity permissions.
- Key backup, rotation and recovery.
- Key sharing when multiple instances serve the same application.
- Authentication behavior after application restart.

Existing authentication cookies may retain previous role claims.
Organizer membership changes are deterministically observed through
fresh authentication sessions.

No production key storage, cookie lifetime or institutional
session-revocation policy is assumed.

Owner: Application and host security operator.

Status: BLOCKED—HOST NOT SPECIFIED.

Local verification: Identity cookie had Secure, HttpOnly, SameSite=Lax and Path=/ with no Expires or Max-Age. Same-user restart retained the ticket. Production key custody and renewal policy remain pending.

## Network, TLS and host process boundaries

The application retains its non-Development exception handler,
HSTS configuration and HTTPS redirection.

Production review must establish:

- Approved hosting environment and TLS termination.
- Trusted proxy and forwarded-header configuration, if applicable.
- Restricted application and SQL Server listening ports.
- Encrypted database transport.
- Least-privilege operating-system process identity.
- Restricted access to configuration, key-ring and diagnostic files.
- Isolation of administrative infrastructure interfaces.

Client-supplied forwarded headers must not be trusted without an
approved proxy configuration.

Owner: Infrastructure operator.

Status: BLOCKED—HOST NOT SPECIFIED.

Local verification: Loopback showed no HSTS, CSP, frame-protection, nosniff or Referrer-Policy headers. Untrusted forwarded addresses did not bypass the account quota.

## Secret management and credential lifecycle

Development database and seed account credentials remain in
approved local user-secrets configuration.

Development seed initialization remains gated by the application
environment.

The tracked application configuration does not require embedded
production connection-string values.

Production credential management must define:

- Credential creation and approval.
- Protected storage and authorized access.
- Credential rotation.
- Compromised credential revocation.
- Configuration changes without source-code commits.
- Access to diagnostic logs, backups and recovery keys.

Tracked files, repository history and ignored local configuration
must be reviewed during verification without publishing secret values.

Owner: Deployment operator and security authority.

Local verification: Development user-secret gating and tracked-input checks reviewed. Production secret handling awaits host approval.

## Authorization and anti-forgery review

| Operation                                  | Required server boundary                                                    |
| ------------------------------------------ | --------------------------------------------------------------------------- |
| Account Login/Register                     | Public POST, anti-forgery and account-post limiter                          |
| Logout                                     | Authenticated POST and anti-forgery                                         |
| Participant Register                       | Authenticated user, eligible Event, duplicate and capacity checks           |
| Participant cancellation                   | Authenticated owner of current Registration and before-start eligibility    |
| Organizer Event mutations                  | Organizer role, persisted Event ownership, lifecycle rules and anti-forgery |
| Organizer Registration oversight           | Organizer role AND (Event ownership OR Administrator role)                  |
| Administrator Event oversight/cancellation | Administrator role and cancellation eligibility                             |
| Organizer membership changes               | Administrator role and Organizer-only membership modification               |
| Category changes                           | Administrator role, anti-forgery, uniqueness and restrictive relationships  |

Administrator-only accounts must not enter the Organizer Registration
endpoint or receive its participant roster links.

The dual-role read exception does not authorize foreign-owner
Organizer mutations.

Administrator self-grant of Organizer remains possible in the
inherited classroom implementation. Independent privilege governance
requires a separate approved identity authority.

Source inspection is complete for the inherited authorization pattern.
Lesson 09 authenticated HTTP verification passed locally.

Local verification: Direct role and owner checks and missing-token HTTP 400 passed.

## Query and data retrieval review

| Query                            | Reviewed implementation                                                                     |
| -------------------------------- | ------------------------------------------------------------------------------------------- |
| Public Event catalog             | Published/upcoming eligibility, search and Category filtering before materialization        |
| Public pagination                | 10/25/50 page sizes, filtered count, stable StartDateTime/Id ordering and bounded retrieval |
| Event Details                    | Published/Cancelled visibility and derived Registration counts                              |
| My Registrations                 | Authenticated user's current rows and eager-loaded Event/Category data                      |
| Organizer Manage                 | Owner-scoped retrieval                                                                      |
| Organizer Registration oversight | Authorized Event lookup before participant projection                                       |
| Administrator Event oversight    | All statuses and owners, stable ordering and bounded 10/25/50 pagination                    |

Public and Administrator query scopes remain intentionally distinct.

The Event-row transaction remains authoritative for Registration and
capacity decisions.

SQL command inspection, page-state regression tests, N+1 review and
approved-environment performance acceptance remains pending.

Local verification: Observed filtered COUNT, deterministic ordering, OFFSET/FETCH and scoped retrieval.

## Static asset delivery

The application uses endpoint-based MapStaticAssets and the existing
default controller route with WithStaticAssets.

The production Release verification must inspect:

- Rendered asset URLs.
- Successful CSS and JavaScript requests where applicable.
- Fingerprinted URLs.
- Cache response headers.
- Negotiated compression.
- Browser Network observations.

Optimization benefits must not be claimed without observed evidence.

Local verification: Fingerprinting, compression, conditional 304 and cache-busting verified in a published Release.

## Evidence context

December 4, 2026 (UTC−04), local Windows Release, SQL Server LocalDB and synthetic identities. See the [RTM](../RTM.md#lesson-09--hardening-regression-testing-and-release-engineering) and [CI provenance](Project1-Traceability.md#continuous-integration-and-release-evidence). Production operators remain pending assignment.

## Readiness decision

Lesson 09 local and CI evidence verified. See the promotion decision below.

## Application-time policy

The inherited application uses local wall-clock Event schedules,
Razor datetime-local inputs and SQL Server datetime2 values.

ApplicationTimeProvider supplies an explicit application time zone
while retaining the injectable UTC clock.

Configuration key: ApplicationTime:TimeZoneId

Provisional classroom configuration: SA Western Standard Time.

The selected configuration preserves the inherited UTC-04 test
convention without daylight-saving adjustments.

Application startup validates that the time-zone setting exists,
resolves to a recognized time zone and satisfies the provisional
non-DST policy.

The application must not silently substitute the host's local zone.

Existing TimeProvider.GetLocalNow calls use the configured
application zone through the registered provider.

This applies to Event eligibility, Event lifecycle decisions,
Registration eligibility, Participant cancellation and displayed
availability controls.

Existing persisted schedule values are not rewritten.

Security-event timestamps use UTC.

The provisional classroom time-zone decision does not establish
institutional or production approval.

### Required time verification

- Fixed-clock behavior before the exact Event start.
- Fixed-clock behavior at the exact Event start.
- Fixed-clock behavior after the exact Event start.
- Application behavior when the underlying clock uses a different
  local time zone.
- Missing and invalid time-zone configuration.
- Consistent UTC-04 behavior across the calendar year.
- Rejection of DST-observing zones under the provisional policy.
- Consistency between server decisions and rendered availability.

Owner: Application maintainer and institutional policy authority.

Local verification: Provisional UTC−04 rules passed before/at/after-start and invalid-zone startup tests.

Production time-zone and DST policy: BLOCKED—POLICY UNDECIDED.

Cloud host verification remains pending for Lesson 10.

## Data classification and exposure inventory

| Data or association                                | Purpose                                              | Authorized audience                                                          | Exposure surfaces                                                                   | Owner                                   | Retention decision                             |
| -------------------------------------------------- | ---------------------------------------------------- | ---------------------------------------------------------------------------- | ----------------------------------------------------------------------------------- | --------------------------------------- | ---------------------------------------------- |
| ApplicationUser.DisplayName and Email              | Account identity, sign-in, participant oversight     | Account holder, authorized Organizer roster, relevant Administrator workflow | Identity tables, account views, authorized Registration views, backups, screenshots | Data/privacy owner                      | Pending institutional policy                   |
| Identity role membership and login state           | Authentication and authorization                     | Server components and authorized role administrators                         | Identity tables, authentication cookies, restricted security logs                   | Identity/security authority             | Pending security policy                        |
| Event.OrganizerId                                  | Ownership and resource authorization                 | Server authorization and approved management workflows                       | Event table, restricted diagnostics and backups                                     | Application/data owner                  | Pending institutional policy                   |
| Registration association and timestamp             | Current participation, capacity and My Registrations | Participant for own records; authorized Organizer oversight                  | Registration table, My Registrations, authorized roster, backups and screenshots    | Data/privacy owner                      | Pending institutional policy                   |
| Administrator role-management actions              | Privilege management and accountability              | Authorized Administrators and designated incident reviewers                  | Restricted security-event logs                                                      | Identity/security authority             | Pending security policy                        |
| SQL backups, diagnostics and verification evidence | Recovery, operations and reproducible verification   | Designated operators and reviewers                                           | Protected backup storage, restricted diagnostic sink and sanitized evidence records | DBA, operations and data/privacy owners | Pending approved retention and disposal policy |

Current Registration rows represent active associations.
They do not establish an immutable Registration history.

No additional retention tables, public exports or hidden historical
records have been introduced.

Screenshots, test fixtures and repository evidence must use
synthetic information or appropriately sanitized records.

## Structured security-event logging

The implemented security-event schema contains:

- occurred_at_utc
- actor_user_id
- action
- target_type
- target_id
- outcome
- request_or_trace_id

Structured ILogger properties:

- OccurredAtUtc
- ActorId
- Action
- TargetType
- TargetId
- Outcome
- TraceId

| Security action          | Recorded boundary                                                          |
| ------------------------ | -------------------------------------------------------------------------- |
| OrganizerGrant           | Successful, denied or failed Organizer membership grant                    |
| OrganizerRemove          | Successful, denied or failed Organizer membership removal                  |
| AdministratorCancelEvent | Successful or denied Administrator Event cancellation                      |
| RegistrationOversight    | Denied roster lookup or successful authorized cross-owner roster retrieval |
| Login                    | Failed authentication attempt without submitted credentials                |

Actor identifiers come from the authenticated server principal
or the server-resolved ApplicationUser.

Successful role changes are logged after Identity reports success.

Successful Administrator cancellation is logged after the
Event transaction commits.

Missing and forbidden roster requests use the same denied
classification without disclosing participant information.

Failed login events do not identify the submitted account.

Security events must not record:

- Passwords.
- Submitted login credentials.
- Participant names or email addresses.
- Complete Registration rosters.
- Authentication cookies.
- Anti-forgery tokens.
- Connection strings.
- SQL credentials.
- Recovery keys.

User and Event identifiers remain restricted operational data.

The application uses structured ILogger messages rather than a
new database audit-history table.

This does not establish immutable audit storage, tamper resistance,
centralized logging, production alerts or approved retention.

Production security-event destination, access, retention,
export and investigation procedures require operator approval.

Owner: Application maintainer and security/operations authority.

Local verification: Trusted actor/target, outcome, trace and UTC fields verified. Roster and credential data excluded.

Production logging policy: BLOCKED—POLICY UNDECIDED.

## Additional operational controls

| Control ID      | Owner                                     | Environment and artifact                  | Check / observation                            | Status                   | Decision or next action                       |
| --------------- | ----------------------------------------- | ----------------------------------------- | ---------------------------------------------- | ------------------------ | --------------------------------------------- |
| OPS-TIME | Application maintainer / policy authority | ApplicationTimeProvider and configuration | Provisional UTC−04 startup and exact-start tests passed | VERIFIED locally | Approve institutional time policy separately. |
| OPS-TIME-POLICY | Institutional policy authority            | Production schedule interpretation        | Institutional zone and DST policy not approved | BLOCKED—POLICY UNDECIDED | Obtain approved policy before promotion       |
| OPS-DATA | Data/privacy owner | Participant and account data inventory | Roster boundaries and negative-disclosure tests passed | BLOCKED—POLICY UNDECIDED | Approve retention and disclosure decisions. |
| OPS-SEC-EVENT | Security/operations owner | Structured ILogger security events | Bounded events, trusted attribution and redaction verified | VERIFIED locally | Approve production sink and access. |

## Security-event verification procedure

Use isolated SQL Server databases, fictional identities and
restricted captured diagnostic output.

Verify:

1. Ordinary Organizer foreign-roster refusal returns HTTP 404.
2. Protected participant information is not disclosed.
3. Authorized dual-role foreign-roster retrieval succeeds.
4. Organizer membership grant and removal produce correct
   structured outcome records.
5. Duplicate and rejected commands are not logged as successful.
6. Administrator cancellation is logged only after successful commit.
7. Ineligible cancellation leaves persisted state unchanged.
8. Failed authentication does not log submitted credentials.
9. Actor identity comes from the server principal rather than
   untrusted form input.
10. Security-event timestamps use UTC.
11. Correlation identifiers remain available.
12. Controlled unexpected faults produce the generic error response.
13. Representative sensitive values are absent from security-event
    messages and user-facing unexpected-error responses.

The HTTP request logging boundary is verified separately using
its configured method, path, status and duration allowlist.

Verification results: local trusted-attribution, refusal and negative-disclosure checks passed.

## Operational readiness decision

The operational registers and [deployment SOP](Operations-SOP.md) identify the owners and outstanding host controls. The [recovery and incident rehearsal](Recovery-and-Incident-Response.md#5-recovery-rehearsal-record) supports the local recovery and incident checks.

## Operational procedure references

- [Deployment SOP](Operations-SOP.md)
- [Recovery and incident response](Recovery-and-Incident-Response.md)
- [Requirements and acceptance evidence](Project1-Traceability.md)
- [Cumulative RTM](../RTM.md)

## Additional operational control records

| Control ID          | Owner                                     | Environment and artifact                     | Check / observation                    | Status                     | Decision or next action                                          |
| ------------------- | ----------------------------------------- | -------------------------------------------- | -------------------------------------- | -------------------------- | ---------------------------------------------------------------- |
| OPS-SESSION | Host security owner | Cookie and Data Protection configuration | Local cookie and restart checks passed | BLOCKED—HOST NOT SPECIFIED | Verify protected production key storage and renewal policy. |
| OPS-INCIDENT | Security/operations owner | Recovery-and-Incident-Response.md | Isolated self-grant/stale-ticket rehearsal passed | VERIFIED locally | Assign responders and escalation contacts. |
| OPS-RECOVERY-POLICY | Data owner / operations owner             | RPO, RTO and retention decisions             | Approved targets not available         | BLOCKED—POLICY UNDECIDED   | Obtain institutional recovery objectives                         |
| OPS-RELEASE | Application maintainer / release reviewer | Release archive, dependency inventory and CI | Release TAR, CI ZIP, failure gate and restoration recorded | VERIFIED for Lesson 09 | Complete documentation validation and approved-host handoff. |

## Current promotion decision

**Lesson 09 checkpoint: NO-GO FOR PRODUCTION PROMOTION.** The later Lesson 10 publication supersedes this decision for the deployed revision. See the [final publication and logging evidence](#final-publication-and-application-logging-correction). Lesson 09 regression, recovery, dependency, Release and CI evidence is complete for this slice. Approved hosting, database principals, key custody, institutional time and privacy policies, recovery objectives, authorized operational owners and live verification remain pending for Lesson 10.

## Lesson 10 hosted production-readiness evidence

At the [production App Service](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net), read-only inspection showed HTTPS-only enabled. HTTP returned 301 to HTTPS with HSTS on sampled HTTPS responses. The Identity authentication cookie had Secure, HttpOnly and SameSite=Lax. Hosted authorization challenges, validation, a generic error page and sampled disclosure checks behaved as documented in the RTM.

### Antiforgery cookie finding

SRS §10.1 NFR-SEC-003 requires ASP.NET Core's normal antiforgery protection for applicable state-changing forms. It specifies no Secure attribute for the antiforgery cookie. MVC is enabled in [Program.cs](../src/CampusEvents/Program.cs#L20), the [Register form](../src/CampusEvents/Views/Account/Register.cshtml#L17) generates a token, and the [Account POST](../src/CampusEvents/Controllers/AccountController.cs#L39) uses `ValidateAntiForgeryToken`. Registration mutation actions also validate the token. No antiforgery cookie policy override is configured, so the framework default `CookieSecurePolicy.None` applies. Hosted forms rendered request tokens and a tokenless POST returned HTTP 400. The separate antiforgery cookie had HttpOnly and SameSite=Strict, with Secure absent. The sampled antiforgery requirement passed. Setting Secure on that cookie is optional hardening under the supplied course documents. [ASP.NET Core 10 defaults](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.antiforgery.antiforgeryoptions.cookie?view=aspnetcore-10.0).

| Control | Result |
|---|---|
| HTTPS and session attributes | PASS for sampled hosted HTTPS, authentication flags, and observed ticket continuity after the PR #5 redeployment. The restored private browser profile reached the Administrator dashboard before a fresh sign-in. Manual restart remains NOT EXECUTED. Key directory metadata was verified separately below. |
| Startup and logging | PARTIAL. Controlled errors showed no technical exception details. Read-only configuration and Windows event log inspection completed. No application log files were available in the standard application directory. |
| Production migration history | PASS. Operator verified the four expected `cemsdb` history rows with EF Core 10.0.13. [Migration IDs](Operations-SOP.md#verified-production-sql-and-firewall-evidence). |
| Production runtime authority | PASS. Operator confirmed only `db_datareader` and `db_datawriter` membership. Effective DML was allowed and CREATE TABLE, ALTER TABLE and ALTER SCHEMA were denied. [Permission results](Operations-SOP.md#verified-production-sql-and-firewall-evidence). |
| SQL firewall cleanup | PASS. The operator removed the Query Editor client rule, confirmed only the two App Service rules remained, and verified continued hosted catalog access. [Firewall inventory](Operations-SOP.md#verified-production-sql-and-firewall-evidence). |
| Browser and accessibility | PASS for hosted Edge and Brave public spot checks and the populated public pager in Edge. Tab and Shift+Tab reached controls with visible focus. Enter activated First, Previous, Next and Last. This records the sampled workflows and populated pager. |
| Performance | PARTIAL. Three hosted catalog responses took 0.507–0.833 s and three Details responses took 0.497–0.625 s. Earlier catalog timed out after 30.014 s and then took 19.891 s. Lesson 09 local Release used 500 Events and 2,000 Registrations. The catalog first response was 3,175.10 ms and warm median 14.68 ms. Details first response was 146.46 ms and warm median 8.26 ms. No formal approval record or approved representative hosted workload was available. |

[Deployment and HTTPS smoke](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) passed. Overall acceptance remains PARTIAL.

The [PR #5 pre/post comparison](Recovery-and-Incident-Response.md#pr-5-post-deployment-persistence) matched the protected fixture digest and confirmed the existing Administrator ticket remained usable after the automatic deploy. Cookie attributes remained Secure, HttpOnly and SameSite=Lax.

The December 6 fictional Coordinator's Organizer grant was removed after Events 24–34 were published. In the separately authorized dual-role check, the original Administrator temporarily received Organizer access, read a foreign roster with HTTP 200, and received 404 for all four foreign Organizer mutations. The Organizer grant was removed, and a fresh private session restored Administrator-only access. [Detailed traceability](../RTM.md#december-6-hosted-dual-role-and-azure-inspection).

### December 6 App Service logging and key storage

| Check | Read-only production result | Status |
|---|---|---|
| App Service log configuration | Application filesystem threshold Error. Application blob Off. HTTP filesystem and blob disabled. Detailed errors and failed-request tracing disabled. Zero enabled Azure Monitor diagnostic log categories. | PASS for configuration inspection |
| Windows startup and log review | SCM returned HTTP 200 for the Windows event log. Aggregate review counted 70 total events and 18 ASP.NET Core Module events. Nine matched startup-success markers, eight matched shutdown markers, and zero matched the tested startup-failure markers. The sampled log produced zero matches for the tested credential-format patterns. | PASS for available Windows log sample |
| Application audit delivery | SCM returned HTTP 404 for the application log directory, with no readable application log sample. Delivery of informational role-grant/removal audit records was not verified. | PARTIAL |
| Data Protection key repository | Authorized SCM listing of `%HOME%\ASP.NET\DataProtection-Keys` returned HTTP 200 and listed one key file. Prior PR #5 verification showed ticket continuity across redeployment. Key material, file identifiers and encryption-at-rest settings were not read or recorded. | PASS for observed directory and ticket continuity |

No logging settings or key-store configuration were changed. The inspected path is the standard Windows App Service key directory. [Microsoft App Service Data Protection guidance](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/azure-apps/?view=aspnetcore-10.0#data-protection-key-ring-and-deployment-slots).

### Production application audit logging diagnosis

Read-only Azure inspection confirmed `ASPNETCORE_ENVIRONMENT=Production`, filesystem application logging at Error, blob application logging Off, and both IIS HTTP logging destinations disabled. No relevant App Service logging overrides were listed. The deployed dependency manifest contains no Azure App Service logging provider or hosting-startup dependency. The app-local SCM extension directory returned 404. The deployed ANCM configuration is in-process with stdout disabled. No active application file sink was confirmed. An empty or absent application log directory is consistent with these observations. Its 404 alone cannot establish which provider, if any, loaded at runtime.

| Channel | Evidence |
|---|---|
| Windows startup diagnostics | `LogFiles/eventlog.xml` contains module startup and shutdown events. It establishes startup diagnostic coverage for the sampled period. |
| IIS web server access logs | Platform HTTP access logs are disabled. These logs are a separate source from ASP.NET Core middleware and controller audit events. |
| ASP.NET Core HTTP metadata | `Program.cs` enables method, path, status and duration only. The middleware emits at Information. Production settings set `Microsoft.AspNetCore` to Warning without the Development-only middleware category override. |
| Application security events | The Account, AdminUsers, Admin and Events controllers emit their structured events at Information. The application default allows Information for these controller categories, but the filesystem threshold of Error excludes Information when an App Service file sink is in use. |

For a bounded, no-additional-service capture, first confirm an active App Service filesystem provider. With that provider confirmed, temporarily select **Application logging (Filesystem) → Information**, retaining the original Error setting for restoration. If HTTP middleware metadata is still filtered, use only the category override `Logging__LogLevel__Microsoft.AspNetCore.HttpLogging.HttpLoggingMiddleware=Information` in a separately authorized maintenance window. App-setting changes recycle the app. The default Information level already covers the application security categories. With the sink and filters verified, use one harmless catalog GET and one deliberate invalid login with a fictional identity, check safe field names and counts in the authorized sink, and restore any temporary settings.

The earlier conditional level change was deferred because the deployed file provider was unconfirmed. On December 6, a later explicit authorization allowed a bounded Information-level attempt regardless of that uncertainty. Azure readback showed Information and unchanged sampled blob, HTTP, detailed error and failed-request tracing flags. The hosted catalog GET and the controlled fictional invalid-login POST each returned HTTP 200, and Login displayed the expected generic refusal. All five subsequent SCM application-directory probes returned HTTP 404 with zero matching files. A finally step restored Error, and Azure readback verified Error and the original sampled flags.

**Actual production application audit delivery remains PARTIAL.** The authorized capture generated the expected hosted responses but yielded no application log data. An approved release that includes the App Service logging provider and activates its diagnostics integration can supply the filesystem sink. A separately authorized, bounded ANCM stdout diagnostic window could capture the existing Console provider if host configuration and recycle restrictions permit it. Neither route was performed. No paid sink, new service, app-setting override, restart, or redeployment was introduced.

[App Service diagnostics and Windows filesystem limits](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs) · [ASP.NET Core App Service logging integration](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/azure-apps/?view=aspnetcore-10.0#logging).

The UC-005 follow-up confirmed that owned lifecycle refusals left the tested Event and registration data unchanged. Both temporary registrations were removed and the fictional Organizer grant was revoked and rechecked. The 11 original demonstration Events remained Published. This functional evidence does not establish application log delivery.

### Final free-tier logging audit

The App Service plan was confirmed as Free F1. Read-only SCM probes of `LogFiles/Application/`, `LogFiles/http/RawLogs/` and `site/wwwroot/logs/` each returned HTTP 404. The Windows event-log sample remains evidence of startup diagnostics. The deployed application file sink was not established, native ANCM stdout is off, and Production filters ASP.NET Core Information-level HTTP metadata at its category threshold. Structured controller events have a separate Information-level category path, with no observed production delivery. The earlier temporary filesystem Information capture and final Error readback establish configuration and test scope. Application audit delivery remains **PARTIAL**.

The minimum future capture is an authorized window with a confirmed functioning provider, an Information threshold for the controller events, and a narrow HTTP middleware override if verifying those metadata events. Restrict access to authorized App Service operators and incident responders. Retain sanitized fields, counts and trace or timestamp correlations in the verification record. Restore temporary settings after the window. There is no approved fixed retention period or verified durable application sink in the current deployment. Any alternate provider release or bounded ANCM stdout window requires separate authorization if it changes deployment or recycles the site.

### Final publication and application logging correction

[Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped.

The prior Windows App Service revision `277035f` lacked the Azure App Service file provider in its dependency manifest and startup registration. ANCM stdout was off. The failed Information capture therefore had no established application file sink. The earlier Error threshold would also filter both requested Information event types even with a sink. For the default providers, the application's ASP.NET Core Warning filter suppresses HTTP middleware Information while the controller categories inherit Information. Microsoft's App Service provider installs a provider-specific rule based on the platform threshold, so the filesystem capture uses that rule. [ASP.NET Core logging provider documentation](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0#azure-app-service), [Microsoft provider threshold source](https://github.com/dotnet/aspnetcore/blob/v10.0.13/src/Logging.AzureAppServices/src/ConfigurationBasedLevelSwitcher.cs).

The correction later deployed by PR #7 supersedes the earlier proposed fallback of an HTTP category override for the filesystem capture. It references the Microsoft provider and calls `AddAzureWebAppDiagnostics()`. The file provider filters informational hosting and SQL command diagnostics to keep raw URL and SQL command telemetry out of the capture. The existing HTTP middleware selects method, path, status and duration. The structured security templates are emitted through ILogger and rendered as text by the filesystem provider. After review and an authorized deployment, use a separately authorized brief Windows filesystem Information window. Observe one catalog GET and one controlled fictional login refusal, then restore the prior setting. Record only sanitized event type, field presence, safe request metadata and timestamp or trace correlation. Restrict raw file access to authorized operators. Windows filesystem logging is temporary. No external sink is required for this capture. [App Service diagnostic logs](https://learn.microsoft.com/en-us/azure/app-service/troubleshoot-diagnostic-logs).

Read-only Azure CLI verification for this correction confirmed the app was Running, HTTPS-only, with application filesystem level Error, application blob Off and both web server log destinations disabled. A local simulation of the App Service filesystem environment used the published Release with disposable LocalDB. A catalog GET and an antiforgery-protected fictional login refusal both returned 200. Information produced method, path, status and duration and the failed Login security message with trace correlation. Error suppressed both Information event types. The sampled files contained no matches for the fictional login identity, password, antiforgery token or query marker. This was a local provider test.

At the local provider checkpoint, production delivery was PARTIAL. The capture below supersedes that limitation for the tested requests. The [representative performance follow-up](../RTM.md#representative-performance-follow-up) adds local phase measurements and preserves the earlier slow browse result. [Consolidated final acceptance](../RTM.md#consolidated-final-acceptance).

### December 6 production application audit verification

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`.

| Check | Operator evidence |
| --- | --- |
| Capture window | Application filesystem logging was temporarily raised from Error to Information. The operator ran a production catalog search and submitted a fictional invalid login. |
| Filesystem delivery | Kudu confirmed the application diagnostics file `diagnostics-20261206.txt` under `LogFiles/Application`, at 12,342 bytes. |
| HTTP metadata | GET and POST methods, request paths, status codes and durations were observed. |
| Security event | Failed Login was observed at 06:31:07.526 UTC on December 6, 2026. The Failed outcome, UTC timestamp and a trace identifier were present. |
| Sensitive-value check | Zero matches for the synthetic email, password and search value. Framework static asset diagnostics included internal physical file paths. Raw records and physical paths are omitted from this evidence. |
| Restoration | The operator restored the original Error filesystem logging level. |

**VERIFIED for tested production application audit delivery.** The result covers the sampled HTTP metadata and failed Login event. The earlier unsuccessful capture and local simulation remain historical checkpoints. [Consolidated final acceptance](../RTM.md#consolidated-final-acceptance).
