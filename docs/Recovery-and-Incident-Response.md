# CEMS — Recovery and Incident Response

## Purpose

This document defines the initial response to application outages,
database failures, migration mismatches and suspected privileged
account misuse.

Recovery and security decisions require the appropriate authorized
operator. Application access does not establish database,
infrastructure or institutional security authority.

## Responsible authorities

| Authority                   | Responsibility                                                                |
| --------------------------- | ----------------------------------------------------------------------------- |
| Application maintainer      | Investigate application behavior, source revision and regression failures     |
| Deployment operator         | Manage approved artifacts, host configuration and application startup         |
| Database administrator      | Verify SQL identity, database integrity, migrations, backups and restoration  |
| Backup operator             | Maintain approved recovery points and execute authorized recovery procedures  |
| Identity/security authority | Investigate privileged accounts, role changes and session containment         |
| Data/privacy owner          | Determine approved handling, disclosure, retention and notification decisions |

Named operators and approved escalation contacts must be assigned
before production promotion.

## 1. Application outage runbook

### Representative symptoms

- Unexpected HTTP 500.
- Unavailable public Event catalog.
- Lost SQL Server connection.
- Application startup failure.
- Database migration mismatch.
- Unexpected authentication or persistence failure.

### Initial non-destructive diagnosis

1. Record the observed symptom, date and UTC timestamp.
2. Identify the affected application environment.
3. Record the HTTP status and available correlation reference.
4. Verify whether the application process is running.
5. Confirm the deployed artifact and source revision.
6. Review restricted application and host diagnostics.
7. Confirm the configured SQL Server and database identity.
8. Verify database connectivity using authorized access.
9. Inspect the applied EF Core migration history.
10. Compare the deployed artifact with the expected schema.
11. Determine whether the failure is isolated or affects multiple workflows.
12. Assign the appropriate escalation owner.

Do not expose technical exception details to application users.

Do not include passwords, connection-string values, authentication
cookies or participant rosters in incident records.

### Symptom-specific decisions

| Symptom                    | Initial investigation                                                                      | Escalation owner                |
| -------------------------- | ------------------------------------------------------------------------------------------ | ------------------------------- |
| HTTP 500                   | Correlation reference, application diagnostics and artifact revision                       | Application maintainer          |
| SQL connection unavailable | SQL service, approved network path, credential configuration and database identity         | DBA and infrastructure operator |
| Migration mismatch         | Applied migration history and deployed artifact compatibility                              | DBA and deployment operator     |
| Catalog unavailable        | HTTP response, database connectivity, query eligibility and application-time configuration | Application maintainer          |
| Startup failure            | Host runtime, protected configuration and process permissions                              | Deployment operator             |
| Session failure            | Cookie behavior, Data Protection key access and host configuration                         | Host security operator          |

### Recovery decision

Select the least disruptive authorized recovery action:

- Correct an identified configuration problem.
- Restore an approved network or database connection.
- Redeploy a compatible, previously approved application artifact.
- Complete an approved migration.
- Recover database data using an authorized restore procedure.
- Escalate when the cause or authority remains uncertain.

Do not drop the application database or use EnsureCreated
as a recovery shortcut.

A binary rollback changes application code, not persisted data.

## 2. Database backup and isolated restore runbook

### Preconditions

- DBA or host operator approval.
- Identified source database.
- Authorized backup destination.
- Protected storage and restricted access.
- Separate recovery database.
- Confirmed sufficient storage.
- Identified recovery point.
- Documented cleanup procedure.

### Isolated restore sequence

1. Confirm the source database and its migration history.
2. Record the expected recovery point and selected record counts.
3. Create an authorized backup of the test database.
4. Verify backup integrity using supported SQL Server facilities.
5. Restore the backup into a separate isolated database.
6. Verify the restored database identity before querying it.
7. Compare restored data against the recorded recovery point.
8. Validate application and schema compatibility.
9. Conduct authorized smoke checks against the restored environment.
10. Record observed results and discrepancies.
11. Remove the isolated recovery database and temporary files
    according to the approved cleanup procedure.

Do not overwrite the original Development or production database
during the isolated recovery rehearsal.

### Required restored-data checks

| Data                 | Required comparison                                        |
| -------------------- | ---------------------------------------------------------- |
| Events               | Identifiers, titles, status, dates, capacity and ownership |
| Registrations        | Current user/Event associations and timestamps             |
| Identity accounts    | Expected account identifiers and approved attributes       |
| Identity roles       | Role records and membership associations                   |
| Categories           | Names, identifiers and Event relationships                 |
| Migration history    | Expected \_\_EFMigrationsHistory records                   |
| Relational integrity | Expected uniqueness, foreign keys and check constraints    |

Use sanitized counts and identifiers in retained evidence.

Restored Identity and participant data remain sensitive.

## 3. Recovery objectives

Recovery Point Objective (RPO) defines the maximum acceptable
loss of recent persisted data.

Recovery Time Objective (RTO) defines the target duration for
restoring usable application service.

| Objective        | Approved target                | Responsible owner                      |
| ---------------- | ------------------------------ | -------------------------------------- |
| RPO              | Pending institutional decision | Data owner and DBA                     |
| RTO              | Pending institutional decision | Operations owner                       |
| Backup retention | Pending approved policy        | Backup operator and data/privacy owner |
| Recovery access  | Pending approved policy        | DBA and security authority             |

Loss of current Registration rows can change capacity,
participant expectations and subsequent registration decisions.

A successful application restart alone is insufficient evidence
that persisted data has been recovered correctly.

## 4. Security incident playbook

### Scenario

An Administrator account unexpectedly grants itself Organizer
membership and subsequently accesses a foreign Event roster.

The inherited application permits Administrator management of
Organizer membership and explicitly permits authorized dual-role
foreign-Event Registration oversight.

These permitted application operations do not establish
independent institutional privilege approval.

Unexpected use may require investigation under an approved
security and privacy policy.

### Detection

1. Identify the unexpected OrganizerGrant security event.
2. Identify the subsequent RegistrationOversight security event.
3. Record UTC timestamps and correlation identifiers.
4. Record the server-resolved actor and target identifiers.
5. Confirm the recorded action outcomes.
6. Escalate to the designated identity/security authority.

Do not export the participant roster merely to demonstrate
that the access occurred.

### Containment

Under authorized security direction:

1. Determine whether the account is compromised.
2. Restrict or suspend affected access when approved.
3. Remove unauthorized role membership when appropriate.
4. Review active authentication sessions.
5. Perform approved session invalidation or credential reset.
6. Review whether further privileged activity occurred.
7. Preserve necessary evidence in restricted storage.

Removing Organizer membership alone does not prove that every
previously issued authentication cookie is immediately invalidated.

Session containment must be verified against the approved
Identity and Data Protection configuration.

### Evidence preservation

Preserve only information needed for the investigation:

- UTC event timestamp.
- Server-resolved actor identifier.
- Action.
- Target type and identifier.
- Outcome.
- Request or trace identifier.
- Relevant artifact and environment identity.
- Authorized role membership observations.

Restrict access to incident evidence.

Do not include raw passwords, cookies, recovery keys,
connection strings or complete participant rosters.

### Investigation

The identity/security authority coordinates the investigation.

Review:

- Whether the role grant was authorized.
- Whether the account or credentials were compromised.
- The extent of foreign-Event oversight activity.
- Whether other roles or application records changed.
- Whether participant information was exposed.
- Whether configuration or infrastructure credentials were affected.
- Whether the application operated according to its current contract.

Escalate possible participant-information exposure to the
designated data/privacy owner.

### Credential and key response

The authorized security and infrastructure operators determine:

- Whether affected account credentials require reset.
- Whether authentication sessions require revocation.
- Whether runtime or migration SQL credentials require rotation.
- Whether Data Protection key material was affected.
- Whether key rotation or recovery is appropriate.
- Whether other protected configuration requires replacement.

Do not destroy or rotate key material without considering
session availability, recovery and evidence requirements.

### Communication and escalation

Notification recipients, reporting obligations and deadlines
follow the approved institutional policy.

The application maintainer does not independently establish
legal, privacy or institutional notification obligations.

### Recovery

1. Confirm approved account and role state.
2. Restore authorized access as directed.
3. Verify authentication and session behavior.
4. Verify Organizer and Administrator authorization boundaries.
5. Verify protected application data and persistence.
6. Confirm that bounded security-event logging remains effective.
7. Obtain the responsible authority's recovery decision.

### Post-incident review

Document:

- Observed incident scope.
- Identified cause.
- Containment and recovery actions.
- Effectiveness of existing controls.
- Evidence limitations.
- Required follow-up decisions.
- Assigned owners.
- Verification procedures for corrective actions.

Review whether independent privilege governance, stronger
session controls or additional approved monitoring is necessary.

## 5. Recovery rehearsal record

| Item                                    | Recorded result                                |
| --------------------------------------- | ---------------------------------------------- |
| Rehearsal type | Actual isolated SQL Server backup and restore. Source contained 500 Events and 2,000 current Registrations. |
| Date | December 4, 2026, 23:05:16 UTC−04 (recorded recovery point) |
| Environment | Windows, SQL Server Express LocalDB 17.0.1000.7, synthetic data |
| Authorized operator | Institutional production operator pending assignment |
| Source database | `CemsL09Perf_d1910c0bae8441e9a42dd2c8291dffde` |
| Separate recovery target | `CemsL09Restore_d1910c0bae8441e9a42dd2c8291dffde` |
| Backup verification | COPY_ONLY and CHECKSUM backup. RESTORE VERIFYONLY succeeded with CHECKSUM. |
| Restore operation | Separate target restored using CHECKSUM and file relocation. |
| Events comparison | Passed. Event fields and ownership matched. |
| Registrations comparison | Passed. Associations and timestamps matched. |
| Identity and roles comparison | Passed. Accounts, roles and memberships matched. |
| Categories and relationships comparison | Passed. Categories and Event references matched. |
| Migration history comparison | Passed. All four migration records matched. |
| Relational integrity comparison | Passed. Indexes, restrictive foreign keys and check constraints matched. |
| Cleanup verification | Both catalogs and backup media removed. Original Development database preserved. |
| Observed discrepancies | None in the recorded data and constraint comparison. Matching digest `9551DF68356EDC838DCD601DD61B9032567FFEFB5C2B0F9C1596D2DE2B7DB852`. |
| Recovery decision | Local rehearsal passed. Production restore authority, RPO, RTO and retention await approval. |

If an authorized restore facility is unavailable, record an
explicit tabletop rehearsal instead of claiming an actual restore.

A tabletop must identify the simulated symptom, procedure,
responsible authority, required evidence, expected result
and outstanding recovery limitations.

The isolated incident rehearsal observed Administrator self-grant of Organizer. The pre-grant ticket stayed denied. A fresh dual-role ticket reached the foreign roster. After Organizer removal, the existing dual-role ticket retained access and a fresh ticket was denied. Structured actor, target, outcome, UTC and trace evidence supported the walkthrough. Immediate revocation of issued tickets remains unverified. Institutional authorization, responders and escalation decisions remain pending.

## 6. Current readiness

Application outage, recovery and incident-response procedures
are documented.

Local outage, restore and incident evidence is recorded above and in the [RTM](../RTM.md#recovery-and-incident-verification). Production escalation contacts, recovery objectives, retention and institutional privacy decisions remain pending.

Production recovery readiness is not yet verified.

## Lesson 10 hosted persistence and recovery record

[Production App Service](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net) · [Successful deployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) · [Lesson 10 handoff](Operations-SOP.md#lesson-10-hybrid-deployment-handoff)

The earlier local SQL Server backup, VERIFYONLY and isolated restore remain the executed recovery evidence. This hosted verification used no live fault or restore. Production recovery authority, recovery point and retention evidence remain open.

Refresh and fresh-session checks passed. The protected pre-restart baseline contained 10 fictional accounts, one Category, 14 Events and one current registration on Event 4, with redacted owners, statuses and role assignments. Snapshot SHA-256 begins `5a7da5520e84`. These fixtures were recorded after the completed deployment.

Both deployment records were idle and the test writes had finished. The authorized SQL activity sign-in failed with error 18456 before active requests or transactions could be checked. No permissions or configuration were changed. Restart and post-restart Event/Registration, startup, session and Data Protection verification were **NOT EXECUTED**.

For the next authorized normal restart or redeployment, require a confirmed clear deployment and write window, retain a redacted before/after comparison of a persisted Event and Registration, and record sanitized startup and session/key behavior.

### Final documentation redeployment baseline

Captured December 5, 2026 at 23:12:42 UTC−04:00 on the existing production deployment. The redacted fixture snapshot independently matched the earlier SHA-256 `5a7da5520e8497c6c41b8c4434629f8c27aaa83e127ff6721210c622312298bd`. It contained 10 fictional accounts, one retained Category and 14 Events. The deployment run still showed the previous successful release.

| Baseline field | Observed value |
|---|---|
| Event 4 | `L10V-5e623 Timed Event`, owner `L10V-5e623 orga`, Published, starts December 5 at 22:26 local app time. |
| Registration evidence | Details HTTP 200, configured capacity 2, current registrations 1, remaining capacity 1. The earlier owner roster verified the fictional Participant. This baseline records the current aggregate count. |
| Same-session evidence | Existing Administrator session reached `/Admin` with HTTP 200. Users, Categories and Event Oversight returned 200. Identity cookie attributes Secure, HttpOnly and SameSite=Lax. No cookie value or credentials were retained as evidence. |

The planned comparison used the same private browser profile to request `/Admin` **before** any fresh sign-in, then compared Event 4, its owner and Published status, current registration count and remaining capacity. This comparison was pending when the baseline was recorded. The result is documented below.

The operator later verified production migration history, effective runtime permissions, and firewall cleanup. That evidence is recorded in the [Lesson 10 SOP](Operations-SOP.md#verified-production-sql-and-firewall-evidence). The earlier write-activity preflight remains a separate record.

#### PR #5 pre-deployment session

On December 5, 2026 at 23:32:16 UTC−04:00, the original private Administrator session reached `/Admin` with HTTP 200, and the redacted fixture snapshot still matched the baseline above. Because that disposable profile had a fixed cleanup deadline, the operator signed in privately to a second disposable profile before the merge. On December 5 at 23:32:38 UTC−04:00, the second profile reached `/Admin` with HTTP 200 and showed the Administrator role. Users, Categories, Event Oversight and Event 4 Details returned 200. Only the Identity cookie attributes were recorded.

This second profile is the one designated for the post-deployment same-session check. Its snapshot again matched SHA-256 `5a7da5520e8497c6c41b8c4434629f8c27aaa83e127ff6721210c622312298bd`. Event 4 remained Published with the same owner, capacity 2, one current registration and one remaining place. [Documentation PR #5](https://github.com/jmulinellitorres/CampusEvents/pull/5) was still open when this baseline was captured.

[PR #5 CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47603408304) passed. At 23:43:31 UTC−04:00, GitHub still showed the PR open and unmerged, so automatic redeployment and the post-deployment comparison remained pending.

#### PR #5 post-deployment persistence

[Automatic deployment run 47604992322](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322) completed successfully for merge commit `64a927bc389d05265d995f6c3820e11d7916b0a8`. The deployment job and live HTTPS smoke step passed.

The local Edge process stopped during the deployment wait. After the run passed, the original private profile was reopened without signing in or copying cookie values. At December 6, 2026, 00:00:30 UTC−04:00, `/Admin` returned HTTP 200 with the Administrator role. A second read confirmed direct access without a redirect and captured the redacted snapshot at 00:00:42.

| Check | Observed after deployment | Status |
|---|---|---|
| Fixture data | Users, Categories, Event Oversight, and Event 4 Details returned HTTP 200. Counts were 10 fictional accounts, one Category, and 14 Events. The digest matched `5a7da5520e8497c6c41b8c4434629f8c27aaa83e127ff6721210c622312298bd`. | PASS |
| Event 4 ownership and capacity | `L10V-5e623 Timed Event` remained Published and owned by `L10V-5e623 orga`. Capacity remained 2, with one current registration and one remaining place. | PASS |
| Authentication continuity | The existing browser profile retained Administrator access across the deploy and local browser reopening without a fresh sign-in. Identity cookie flags remained Secure, HttpOnly, and SameSite=Lax. | PASS |
| Key storage and startup logs | The existing ticket worked after redeployment. Direct inspection of the production key ring and sanitized App Service application startup logs was outside this check. | NOT EXECUTED |

The aggregate registration count was compared through hosted Details. No production writes, manual restart, redeployment, merge, or login were performed during the deployment or post-deployment probe.

#### Temporary account and access handling

For the December 6 catalog follow-up, one fictional Coordinator was registered. The generated password was held in process memory for registration and login. The account received Organizer access and published the 11 demonstration Events. Its Organizer grant was removed and the Administrator user list confirmed that the account was ordinary. The controlled browser contexts were then closed. The original Administrator account retained its existing role assignments.

At the earlier catalog checkpoint, no additional Administrator was provisioned. The later authorized verification used the original Administrator with a temporary Organizer grant, removed in the cleanup path. A fresh private login restored Administrator-only access. The original Administrator's existing role and credentials were preserved. This was a fresh-session check. The historical isolated results about already-issued tickets remain valid.

### December 6 hosted incident-control evidence

The fresh dual-role session read the foreign Event 4 roster and its one current registration. Four foreign Organizer mutations were rejected with HTTP 404, and the before and after Event details digests matched. After grant removal, the fresh Administrator-only session retained Administration access and received HTTP 403 from the roster and Organizer management.

Existing Azure access verified the Windows application event log and the Data Protection directory without configuration changes. One key file was observed by directory metadata. No key contents or raw log records were retained in the evidence, and the application filesystem directory did not provide a readable audit sample. [Sanitized logging and storage inspection](Production-Readiness.md#december-6-app-service-logging-and-key-storage).

The follow-up distinguished module startup diagnostics from application audit delivery. The Windows event log remains useful for startup triage. No active application filesystem logging provider was established, and ANCM stdout was disabled. After later authorization, a temporary Information-level capture produced expected hosted HTTP responses but no application files. The filesystem threshold was restored and verified at Error. During any future authorized application logging window, retain only sanitized classification, timestamp or trace correlation, and observed fields. [Application audit logging diagnosis and capture](Production-Readiness.md#production-application-audit-logging-diagnosis).

The authorized fictional UC-005 fixtures were cleaned up through the application. Both temporary registrations were removed, future Event 36 was Cancelled and unused Draft 37 was deleted. Event 35 is a started Published Event with zero registrations and remains under the supported lifecycle. The temporary Organizer grant was removed and ordinary access was confirmed. The original demonstration Events were preserved. [Hosted lifecycle evidence](../RTM.md#production-application-audit-logging-and-uc-005-refusal-closeout).

### Final cleanup and recovery scope

Existing protected verification evidence confirmed that the original Administrator retained its role and a fresh session after temporary Organizer removal had Administrator-only access. The fictional Organizers were returned to ordinary access, and no extra Administrator was provisioned during these checks. The final audit used that prior evidence for account cleanup. No disposable verification browser profile or matching verification process was found.

The final SQL firewall and logging readback confirmed cleanup. The public catalog returned HTTP 200 and all 11 graded demonstration Events, IDs 24–34. No recovery action or restart was performed for this audit. The earlier PR #5 data and ticket comparison remains the persistence evidence. [Final read-only cleanup](Operations-SOP.md#final-read-only-production-cleanup-audit).

### Final publication and recovery evidence

[Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped.

The PR #5 comparison remains the observed data and same-ticket recovery evidence. The later key-directory and Windows startup-log inspection supersedes the PR #5 inspection gap within its read-only scope. The earlier application audit delivery limitation is superseded for the December 6 catalog and failed-login capture. [Consolidated final acceptance](../RTM.md#consolidated-final-acceptance).

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`. Kudu confirmed filesystem delivery of HTTP metadata and the failed Login event. The operator restored Error after capture. The incident evidence records sanitized findings because the file also contained framework diagnostics with internal physical paths. [Production audit verification](Production-Readiness.md#december-6-production-application-audit-verification).
