# Project 1 — CEMS traceability and acceptance evidence

## Requirement status legend

- PLANNED: requirement-related implementation is scheduled.
- DEFERRED: requirement-related work has an explicit approved deferral.
- PARTIAL: only part of the required scope is complete or supported by observed results.
- IMPLEMENTED—UNVERIFIED: implementation exists; the relevant observed check is outstanding.
- VERIFIED FOR LESSON SLICE: a bounded behavior has been observed successfully.
- FAILED: an executed check did not meet its expected result.

Place pending procedures in the verification/evidence field and enter their observed results after execution.

## Inherited verification evidence

The root [RTM.md](../RTM.md) contains the cumulative requirements traceability and dated verification records for Lessons 01–08.

These records retain their original execution dates, environments, procedures, observed outcomes and requirement statuses.

Accepted Lesson 08 baseline:

- Branch: `lesson-08`
- Commit: `acac1c6659912e0eda9f6fcd0419421505591dec`
- Commit message: Lesson 08: Implemented and Verified
- Verification date: December 4, 2026
- Environment: Windows, .NET SDK 10.0.400, EF Core 10.0.13, SQL Server LocalDB and Microsoft Edge 158.0.4370.45
- Build: Release, 0 warnings and 0 errors
- Automated verification: 90 passed, 0 failed, 0 skipped
- Manual verification: 12/12 prescribed scenarios passed
- Implementation checkpoints: 20/20 passed
- Category migration: `20261205014300_EnforceCategoryNameUniqueness`

The inherited results establish the accepted Lesson 08 baseline. They are not represented as newly executed Lesson 09 evidence.

## Requirement and acceptance records

| Requirement / Reference | Implementation / Artifact          | Verification / Evidence    | Status                 | Notes                                                                                                |
| ----------------------- | ---------------------------------- | -------------------------- | ---------------------- | ---------------------------------------------------------------------------------------------------- |
| AC-010                  | tests/CampusEvents.Tests/          | NOT EXECUTED for Lesson 09 | IMPLEMENTED—UNVERIFIED | Record discovery, actual result and date. The accepted Lesson 08 baseline contains 90 passing cases. |
| AC-012                  | Release publication; approved host | NOT EXECUTED               | PARTIAL                | Host, URL, migration and live smoke evidence pending. See Production-Readiness.md.                   |

## Evidence context

Date: Pending | Environment / dataset: Pending | Procedure / command or scenario: Pending | Observed outcome: Not executed | Commit / repository reference: Pending

## Operational control records

Operational controls are maintained separately in [Production-Readiness.md](Production-Readiness.md).

Operational verification does not automatically establish complete SRS acceptance.

## Release decision

Pending Lesson 09 implementation, regression verification, operational readiness review and Release artifact preparation.

Approved host deployment and live acceptance evidence remain pending for Lesson 10.
