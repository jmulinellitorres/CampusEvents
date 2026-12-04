# Campus Events Management System (CEMS)

## Requirements Traceability Matrix (RTM)

SRS Version: 1.4.0

## Lesson 01 — SRS to MVC: First Vertical Slice

Verification date: 2026-12-03

| Requirement / Reference | Implementation / Artifact                                                                     | Verification / Evidence                                                                                            | Status       | Notes                                                                                                                             |
| ----------------------- | --------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ | ------------ | --------------------------------------------------------------------------------------------------------------------------------- |
| SRS §3.1–3.2            | `Program.cs`, MVC project, `wwwroot/css/site.css`, `tests/CampusEvents.Tests`, Git repository | Build succeeded; 1/1 automated tests passed; 9/9 manual checks passed on 2026-12-03.                               | **PARTIAL**  | MVC architecture contributes to the broader design constraints. Remaining requirements will be implemented in subsequent lessons. |
| SRS §9.2                | `GET /Events` → controller → Razor → HTML                                                     | Browser Network inspection confirmed GET /Events returned HTTP 200 OK with Content-Type: text/html; charset=utf-8. | **VERIFIED** | HTML response observed on 2026-12-03.                                                                                             |

### Manual Verification Evidence

| Scenario          | Actual Result                                                             | Status |
| ----------------- | ------------------------------------------------------------------------- | ------ |
| Root page         | Home page renders correctly.                                              | PASS   |
| Events route      | Student Research Showcase renders correctly.                              | PASS   |
| HTML contract     | GET /Events returned HTTP 200 OK; Content-Type: text/html; charset=utf-8. | PASS   |
| Static CSS        | HTTP 200 OK (from memory cache); Content-Type: text/css.                  | PASS   |
| Shared navigation | Home, Events, and Privacy navigation works.                               | PASS   |
| Keyboard access   | Keyboard navigation and visible focus verified.                           | PASS   |
| Narrow viewport   | Responsive layout verified.                                               | PASS   |
| Invalid action    | Invalid action check passed.                                              | PASS   |
| Diagnostic trace  | Controller diagnostic check passed.                                       | PASS   |

Manual verification summary: 9 passed, 0 failed.

### Automated Verification Evidence

Verification date: 2026-12-03

- `dotnet build`: PASS — Both projects compiled successfully.
- `dotnet test --list-tests`: PASS — 1 test discovered.
- `dotnet test`: PASS — 1 passed, 0 failed, 0 skipped.
- Test: `Index_ReturnsViewWithExpectedTemporaryTitle`.
- Target framework: .NET 10.0.
- Git staged-diff review: PASS — Reviewed staged source and documentation files.

## Lesson 02 — Relational Data and the Public Event Catalog

### Verification Evidence

- Date: December 4, 2026
- Environment: Windows, Development
- Framework: .NET 10.0
- EF Core: 10.0.13
- Database: SQL Server Express LocalDB
- Migration: InitialCemsCatalog
- Host time zone: SA Western Standard Time (UTC−04:00)
- Build: PASS — 0 errors, 0 warnings
- Automated tests: 2 discovered, 2 passed, 0 failed, 0 skipped
- Test duration: 10.4 seconds
- Manual verification: 9 reported checks passed

### Requirements Traceability

| Requirement / Reference                         | Implementation / Artifact                               | Verification / Evidence                                                                  | Status                 | Notes                                                                       |
| ----------------------------------------------- | ------------------------------------------------------- | ---------------------------------------------------------------------------------------- | ---------------------- | --------------------------------------------------------------------------- |
| UC-001                                          | EventsController.Index, Details; Events Razor Views     | Catalog and Details browser scenarios passed                                             | PARTIAL                | Search, filtering, pagination and registration availability remain pending. |
| FR-SRH-001 / BR-EVT-005                         | EventsController.Index; Views/Events/Index.cshtml       | Automated catalog test and manual public-list verification passed                        | VERIFIED               | Published upcoming Events only.                                             |
| FR-SRH-002                                      | EventsController.Index                                  | Automated ordering test and chronological browser observation passed                     | VERIFIED               | StartDateTime ordering and ID tie-breaker.                                  |
| FR-SRH-003                                      | EventsController.Details; Views/Events/Details.cshtml   | Published Details browser checks and automated Draft/missing-ID tests passed             | VERIFIED               | Controlled HTTP 404 verified.                                               |
| FR-SRH-004                                      | Views/Events/Details.cshtml                             | Event fields and configured capacity displayed successfully                              | PARTIAL                | Current registration availability remains pending.                          |
| FR-SRH-008                                      | Published-only Details query                            | Direct-link Cancelled Event behavior pending                                             | DEFERRED               | Cancelled Event direct-link visibility remains pending.                     |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004            | ApplicationDbContext; InitialCemsCatalog                | Migration applied successfully; explicit constraint inspection not separately documented | IMPLEMENTED—UNVERIFIED | Date, capacity and Category constraints mapped.                             |
| BR-CAT-001                                      | Category relational mapping                             | Category-name uniqueness scenario pending                                                | DEFERRED               | Case-insensitive uniqueness remains pending.                                |
| BR-CAT-002                                      | Event–Category restricted-delete mapping                | Explicit foreign-key inspection not separately documented                                | IMPLEMENTED—UNVERIFIED | Restricted deletion configured.                                             |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration, 404 handling, Razor Views and site.css   | Error handling, keyboard accessibility and responsive checks passed                      | PARTIAL                | Broader acceptance verification remains pending.                            |
| NFR-PER-001–002                                 | EventsController.Index                                  | Generated SQL and executed command inspection passed                                     | PARTIAL                | Eligibility evaluated in SQL; result count remains unbounded.               |
| AC-001 / AC-005 / AC-008–011 / AC-013           | Relational models, queries, migrations, tests and setup | Successful migration, persistence checks, automated tests and browser verification       | PARTIAL                | Remaining application workflows require verification.                       |

### Manual Verification

| Scenario                          | Result       |
| --------------------------------- | ------------ |
| Public catalog                    | PASS         |
| Exclusion boundary                | PASS         |
| Real persistence                  | PASS         |
| Details relations                 | PASS         |
| Controlled not-found — Missing ID | PASS         |
| Controlled not-found — Draft ID   | PASS         |
| Query evidence                    | PASS         |
| Keyboard and semantics            | PASS         |
| Responsive interface              | PASS         |
| Empty public result               | NOT EXECUTED |

### Automated Regression Tests

| Test                                                                          | Result       |
| ----------------------------------------------------------------------------- | ------------ |
| Index_ReturnsPublishedUpcomingEventsInChronologicalOrder                      | PASS         |
| Details_DraftOrMissing_ReturnsEventNotFoundWith404                            | PASS         |
| DevelopmentSeedTests.SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData | NOT EXECUTED |

The two authored controller regression tests passed against isolated SQL Server databases. The additional seed resilience verification remains pending.
