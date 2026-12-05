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

| Control ID   | Owner                     | Environment and artifact                               | Check / observation                                        | Status                     | Decision or next action                                     |
| ------------ | ------------------------- | ------------------------------------------------------ | ---------------------------------------------------------- | -------------------------- | ----------------------------------------------------------- |
| OPS-ACCOUNT  | Application maintainer    | Account endpoints and HTTP tests                       | Five requests per minute per path/IP partition implemented | NOT VERIFIED               | Execute limiter tests and approve production traffic policy |
| OPS-HTTP-LOG | Application/host operator | HTTP logging middleware and restricted diagnostic sink | Metadata-only logging configured                           | NOT VERIFIED               | Verify 200/429/500 metadata and sensitive-value exclusions  |
| OPS-SQL      | Deployment operator / DBA | Runtime and migration identities                       | LocalDB configuration reviewed                             | BLOCKED—HOST NOT SPECIFIED | Confirm separate production principals                      |
| OPS-RECOVERY | Backup operator           | Isolated SQL recovery                                  | Pending rehearsal                                          | NOT VERIFIED               | Confirm restore access and target                           |

## Environment and configuration inventory

The inherited application targets net10.0 and uses ASP.NET Core MVC,
Identity, EF Core SQL Server and SQL Server LocalDB for Development.

The accepted Lesson 08 environment used .NET SDK 10.0.400 and
EF Core 10.0.13. Lesson 09 tooling and dependency versions must
be confirmed during verification.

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
- Partition: normalized request path and remote IP address.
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

Application verification: NOT VERIFIED.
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

Status: NOT VERIFIED.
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

Status: NOT VERIFIED.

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
Lesson 09 authenticated HTTP verification remains pending.

Status: NOT VERIFIED.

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
performance measurements remain pending.

Status: NOT VERIFIED.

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

Status: NOT VERIFIED.

## Evidence context

- Verification date: Pending
- Environment: Pending
- Application revision: Pending
- Verification procedures: Pending
- Observed results: Not executed
- Responsible operators: Pending assignment

## Readiness decision

NOT VERIFIED.

Application source inspection and initial hardening are in progress.

Regression tests, database privilege verification, security-event
redaction, recovery rehearsal, dependency review and Release evidence
remain pending.

Production hosting, institutional policy decisions and live deployment
verification remain pending.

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

Application verification: NOT VERIFIED.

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

Application verification: NOT VERIFIED.

Production logging policy: BLOCKED—POLICY UNDECIDED.

## Additional operational controls

| Control ID      | Owner                                     | Environment and artifact                  | Check / observation                            | Status                   | Decision or next action                       |
| --------------- | ----------------------------------------- | ----------------------------------------- | ---------------------------------------------- | ------------------------ | --------------------------------------------- |
| OPS-TIME        | Application maintainer / policy authority | ApplicationTimeProvider and configuration | Explicit provisional UTC-04 clock configured   | NOT VERIFIED             | Execute fixed-clock and configuration tests   |
| OPS-TIME-POLICY | Institutional policy authority            | Production schedule interpretation        | Institutional zone and DST policy not approved | BLOCKED—POLICY UNDECIDED | Obtain approved policy before promotion       |
| OPS-DATA        | Data/privacy owner                        | Participant and account data inventory    | Purpose and exposure surfaces identified       | BLOCKED—POLICY UNDECIDED | Approve retention and disclosure decisions    |
| OPS-SEC-EVENT   | Security/operations owner                 | Structured ILogger security events        | Bounded action metadata implemented            | NOT VERIFIED             | Execute negative-disclosure and outcome tests |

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

Verification results: NOT EXECUTED.

## Operational readiness decision

| Control                              | Responsible owner                         | Evidence/location                                         | Decision or outstanding action                                                     |
| ------------------------------------ | ----------------------------------------- | --------------------------------------------------------- | ---------------------------------------------------------------------------------- |
| HTTP/account abuse control           | Application maintainer                    | Account HTTP tests and account-post policy                | Laboratory budget implemented; verification and production policy pending          |
| HTTP request diagnostics             | Application/host operator                 | HTTP logging middleware and restricted log capture        | Metadata allowlist implemented; redaction verification and production sink pending |
| Application and SQL privileges       | Deployment operator / DBA                 | Configuration inventory and privilege matrix              | Runtime and migration authority separation pending host approval                   |
| Authentication sessions and key ring | Host security owner                       | Cookie, key-ring and proxy policy                         | Persistent storage, encryption and restart verification pending                    |
| Application time                     | Application maintainer / policy authority | ApplicationTimeProvider and ApplicationTime configuration | Provisional classroom policy implemented; institutional approval pending           |
| Participant information              | Data/privacy owner                        | Data exposure inventory and negative-disclosure checks    | Access, retention and redaction verification pending                               |
| Security-event logging               | Security/operations owner                 | Structured ILogger events                                 | Outcome and sensitive-data exclusion checks pending                                |
| Database recovery                    | DBA / backup operator                     | Recovery-and-Incident-Response.md                         | Isolated rehearsal and approved RPO/RTO pending                                    |
| Incident response                    | Security/operations owner                 | Privileged identity and foreign-roster playbook           | Escalation contacts and institutional decisions pending                            |
| Release provenance                   | Application maintainer / release reviewer | Operations-SOP.md and CI evidence                         | Dependency review, artifact checksum and CI verification pending                   |

## Operational procedure references

- [Deployment SOP](Operations-SOP.md)
- [Recovery and incident response](Recovery-and-Incident-Response.md)
- [Requirements and acceptance evidence](Project1-Traceability.md)
- [Cumulative RTM](../RTM.md)

## Additional operational control records

| Control ID          | Owner                                     | Environment and artifact                     | Check / observation                    | Status                     | Decision or next action                                          |
| ------------------- | ----------------------------------------- | -------------------------------------------- | -------------------------------------- | -------------------------- | ---------------------------------------------------------------- |
| OPS-SESSION         | Host security owner                       | Cookie and Data Protection configuration     | Production persistence not established | BLOCKED—HOST NOT SPECIFIED | Configure protected key storage and verify restart behavior      |
| OPS-INCIDENT        | Security/operations owner                 | Recovery-and-Incident-Response.md            | Incident procedures documented         | NOT VERIFIED               | Assign authorized operators and escalation contacts              |
| OPS-RECOVERY-POLICY | Data owner / operations owner             | RPO, RTO and retention decisions             | Approved targets not available         | BLOCKED—POLICY UNDECIDED   | Obtain institutional recovery objectives                         |
| OPS-RELEASE         | Application maintainer / release reviewer | Release archive, dependency inventory and CI | Release verification pending           | NOT VERIFIED               | Execute build, tests, audit, packaging and checksum verification |

## Current promotion decision

NO-GO FOR PRODUCTION PROMOTION.

The deployment SOP, outage runbook, isolated restore procedure
and security incident playbook are documented.

Application regression verification, recovery rehearsal,
dependency assessment, Release packaging and CI evidence
remain outstanding.

Production hosting, database principals, key custody, institutional
time policy, privacy decisions and authorized operational ownership
must be approved before live promotion.

Unresolved operational controls remain pending or blocked.
They are not represented as verified SRS acceptance.
