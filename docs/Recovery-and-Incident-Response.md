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
