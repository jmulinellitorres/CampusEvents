# Campus Events Management System (CEMS)

## Requirements Traceability Matrix (RTM)

**SRS Document Version:** 1.4.0  
**Approved SRS Baseline:** 1.3.3  
**CR-005:** Proposed — Pending Approval

## Lesson 01 — SRS to MVC: First Vertical Slice

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference | Implementation / Artifact                                                                     | Verification / Evidence                                                                                             | Status   | Notes                                                                                                                         |
| ----------------------- | --------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------- | -------- | ----------------------------------------------------------------------------------------------------------------------------- |
| SRS §3.1–3.2            | `Program.cs`, MVC project, `wwwroot/css/site.css`, `tests/CampusEvents.Tests`, Git repository | Build succeeded; 1/1 automated tests passed; 9/9 manual checks passed on 2026-12-03. Git staged-diff review passed. | PARTIAL  | MVC architecture contributes to the broader design constraints; remaining SRS work will be implemented in subsequent lessons. |
| SRS §9.2                | `GET /Events` → controller → Razor → HTML                                                     | Browser Network inspection confirmed GET /Events returned HTTP 200 OK with Content-Type: text/html; charset=utf-8.  | VERIFIED | HTML response observed on 2026-12-03.                                                                                         |

### Evidence Context

- Verification date: 2026-12-03.
- Environment: Windows, Development.
- Target framework: .NET 10.0.
- Build: PASS.
- Automated tests: 1 discovered, 1 passed, 0 failed, 0 skipped.
- Manual verification: 9 passed, 0 failed.
- Git staged-diff review: PASS.
- Commit: `24fd79b` — Lesson 01: Implemented and Verified.

### Manual Verification Evidence

| Scenario          | Actual Result                                                             | Status |
| ----------------- | ------------------------------------------------------------------------- | ------ |
| Root page         | Home page renders correctly.                                              | PASS   |
| Events route      | Student Research Showcase renders correctly.                              | PASS   |
| HTML contract     | GET /Events returned HTTP 200 OK; Content-Type: text/html; charset=utf-8. | PASS   |
| Static CSS        | HTTP 200 OK; Content-Type: text/css.                                      | PASS   |
| Shared navigation | Home, Events, and Privacy navigation works.                               | PASS   |
| Keyboard access   | Keyboard navigation and visible focus verified.                           | PASS   |
| Narrow viewport   | Responsive layout verified.                                               | PASS   |
| Invalid action    | Invalid action check passed.                                              | PASS   |
| Diagnostic trace  | Controller diagnostic check passed.                                       | PASS   |

### Automated Verification Evidence

| Verification                                  | Observed Result                                 | Status |
| --------------------------------------------- | ----------------------------------------------- | ------ |
| `dotnet build`                                | Both projects compiled successfully.            | PASS   |
| `dotnet test --list-tests`                    | 1 test discovered.                              | PASS   |
| `Index_ReturnsViewWithExpectedTemporaryTitle` | Expected temporary Event title returned.        | PASS   |
| `dotnet test`                                 | 1 passed, 0 failed, 0 skipped.                  | PASS   |
| Git staged-diff review                        | Staged source and documentation files reviewed. | PASS   |

---

## Lesson 02 — Relational Data and the Public Event Catalog

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference                         | Implementation / Artifact                                              | Verification / Evidence                                                                                                                                                                                             | Status                 | Notes                                                                                                                                                                      |
| ----------------------------------------------- | ---------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| UC-001                                          | `EventsController.Index`, `Details`; Events Razor Views                | Catalog and Details browser scenarios passed.                                                                                                                                                                       | PARTIAL                | Public catalog and Details retrieval are implemented. Remaining acceptance behavior at this lesson: search, Category filtering, pagination, and registration availability. |
| FR-SRH-001 / BR-EVT-005                         | `EventsController.Index`; `Views/Events/Index.cshtml`                  | Migrated SQL Server catalog test passed; public-list browser observation passed.                                                                                                                                    | VERIFIED               | The public catalog query uses the Published/upcoming predicate.                                                                                                            |
| FR-SRH-002                                      | `EventsController.Index`                                               | Ordering assertion passed; chronological order observed.                                                                                                                                                            | VERIFIED               | Chronological order and ID tie-breaker are implemented.                                                                                                                    |
| FR-SRH-003                                      | `EventsController.Details`; `Views/Events/Details.cshtml`              | Required manual Published Details browser scenario passed; automated Draft/missing-ID 404 test passed.                                                                                                              | VERIFIED               | Details and controlled missing-resource response are implemented.                                                                                                          |
| FR-SRH-004                                      | `Views/Events/Details.cshtml`                                          | Displayed Event fields and configured capacity verified.                                                                                                                                                            | PARTIAL                | Current availability requires the active-registration count.                                                                                                               |
| FR-SRH-008                                      | Published-only `Details` query                                         | Direct-link Cancelled Event scenario deferred.                                                                                                                                                                      | DEFERRED               | Remaining acceptance behavior: direct Details access to previously Published Cancelled Events with their cancelled status visible.                                         |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004            | `ApplicationDbContext`; `InitialCemsCatalog` migration                 | Migration applied successfully. Source and migration inspection confirmed date and capacity check constraints and the Event–Category foreign key. Applied database constraint inspection not separately documented. | IMPLEMENTED—UNVERIFIED | Date, capacity, and Category constraints are mapped in the initial migration.                                                                                              |
| BR-CAT-001                                      | Category relational mapping                                            | Category-name uniqueness scenario deferred.                                                                                                                                                                         | DEFERRED               | Remaining acceptance behavior: case-insensitive Category-name uniqueness.                                                                                                  |
| BR-CAT-002                                      | Event–Category restricted-delete mapping                               | Source and migration inspection confirmed restricted Category deletion. Applied database FK inspection not separately documented.                                                                                   | IMPLEMENTED—UNVERIFIED | Restricted Category deletion is configured.                                                                                                                                |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration and 404 handling; `Views/Events`; `wwwroot/css/site.css` | Keyboard/focus inspection, error-page observation, and responsive viewport checks passed.                                                                                                                           | PARTIAL                | Security, accessibility, and responsive behavior require environment-specific observations.                                                                                |
| NFR-PER-001–002                                 | Composed public query in `EventsController.Index`                      | Generated SQL and executed database-command logs inspected.                                                                                                                                                         | PARTIAL                | Eligibility is evaluated in SQL, but result count remains unbounded in this lesson.                                                                                        |
| AC-001 / AC-005 / AC-008–011 / AC-013           | Relational models, queries, migrations, tests, and setup workflow      | Successful migration, application restart, automated tests, browser checks, and repository updates recorded.                                                                                                        | PARTIAL                | Record requirements individually as their related workflows and checks are completed.                                                                                      |

### Evidence Context

- Verification date: 2026-12-04.
- Environment: Windows, Development.
- Framework: .NET 10.0.
- EF Core: 10.0.13.
- Database: SQL Server Express LocalDB.
- Migration: `InitialCemsCatalog`.
- Host time zone: SA Western Standard Time (UTC−04:00).
- Automated test clock: Fixed UTC−04.
- Build: PASS — 0 errors, 0 warnings.
- Automated tests: 2 discovered, 2 passed, 0 failed, 0 skipped.
- Test duration: 10.4 seconds.
- Manual verification: 10 reported checks passed.
- Implementation commit: `ad96ee0` — Lesson 02: Implemented and Verified.
- Evidence update commit: `9309eda` — Lesson 02: Update verification evidence.

### Manual Verification

| Scenario                          | Result |
| --------------------------------- | ------ |
| Public catalog                    | PASS   |
| Exclusion boundary                | PASS   |
| Real persistence                  | PASS   |
| Details relations                 | PASS   |
| Controlled not-found — Missing ID | PASS   |
| Controlled not-found — Draft ID   | PASS   |
| Empty public result               | PASS   |
| Query evidence                    | PASS   |
| Keyboard and semantics            | PASS   |
| Responsive interface              | PASS   |

### Automated Regression Tests

| Test                                                                            | Result       |
| ------------------------------------------------------------------------------- | ------------ |
| `Index_ReturnsPublishedUpcomingEventsInChronologicalOrder`                      | PASS         |
| `Details_DraftOrMissing_ReturnsEventNotFoundWith404`                            | PASS         |
| `DevelopmentSeedTests.SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData` | NOT EXECUTED |

The two executed controller regression tests passed against isolated SQL Server databases.

### Migration and Database Verification Evidence

| Implementation / Artifact                           | Verification / Evidence                                                                                              | Status                 |
| --------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------- | ---------------------- |
| `CK_Events_StartBeforeEnd`                          | Source and migration inspection confirmed `[StartDateTime] < [EndDateTime]`.                                         | PASS                   |
| `CK_Events_CapacityPositive`                        | Source and migration inspection confirmed `[Capacity] > 0`.                                                          | PASS                   |
| `FK_Events_Categories_CategoryId`                   | Source and migration inspection confirmed the Event–Category foreign key and restricted deletion.                    | PASS                   |
| `FK_Events_AspNetUsers_OrganizerId`                 | Source and migration inspection confirmed the Event–Organizer foreign key and restricted deletion.                   | PASS                   |
| `InitialCemsCatalog`                                | Migration applied successfully to SQL Server LocalDB.                                                                | PASS                   |
| Applied database check constraints and foreign keys | Explicit database inspection not separately documented.                                                              | IMPLEMENTED—UNVERIFIED |
| `DbInitializer.SeedAsync`                           | Source inspection confirmed independent initialization of the seed Organizer, Categories, and missing sample Events. | PASS                   |
| Seed resilience and partial-data verification       | Dedicated regression and three partial-data scenarios not executed.                                                  | NOT EXECUTED           |
| `IsolatedSqlServerDatabase`                         | Source inspection confirmed migration-backed isolated database creation and guarded fixture-owned database cleanup.  | PASS                   |

Source inspection performed on 2026-12-04 against the `lesson-02` repository branch. Passing source inspections do not independently establish database runtime behavior.

---

## Lesson 03 — Search, Filtering, Pagination, and View-Specific Models

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference       | Implementation / Artifact         | Verification / Evidence                                                                                                                               | Status                    | Notes                                                                                                                                  |
| ----------------------------- | --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| UC-001                        | Events Index and retained Details | Browser catalog, search, Category filtering, pagination, and Details scenarios completed.                                                             | PARTIAL                   | Registration availability and Cancelled Details remain open.                                                                           |
| FR-SRH-001–002                | EventsController.Index            | SQL Server eligibility and ordering regression passed.                                                                                                | VERIFIED FOR LESSON SLICE | Retained baseline; regression output recorded.                                                                                         |
| FR-SRH-003                    | Details action and View           | Details 404 regression passed; existing Details page verified.                                                                                        | VERIFIED FOR LESSON SLICE | Retained behavior verified.                                                                                                            |
| FR-SRH-004 / FR-SRH-008       | Details scope                     | Availability and Cancelled direct-link behavior pending.                                                                                              | PARTIAL                   | Complete availability calculations and previously Published Cancelled-event Details visibility.                                        |
| FR-SRH-005–006                | Index predicates and GET form     | Combined-filter regression passed; browser search and Category filtering verified.                                                                    | VERIFIED FOR LESSON SLICE | Intersection and public eligibility verified.                                                                                          |
| FR-SRH-007                    | Index empty state                 | Zero-match assertion passed; browser no-results presentation verified.                                                                                | VERIFIED FOR LESSON SLICE | Empty result verified; individual browser HTTP 200 observation not separately documented.                                              |
| FR-SRH-009                    | Count, bounds, and navigation     | Allowed-size pagination regression passed; configurable pagination browser checkpoint completed.                                                      | PARTIAL                   | Supported page sizes and bounded retrieval verified; individual carried-criteria and navigation verification remains to be documented. |
| SRS §11                       | Page normalization                | Boundary tests and malformed GET requests passed.                                                                                                     | VERIFIED FOR LESSON SLICE | First, last, and empty page policies verified; unsupported page sizes return HTTP 400.                                                 |
| NFR-PER-002                   | Database query                    | Query inspection and bounded-row assertions passed. SQL logs show COUNT, ORDER BY, OFFSET, and FETCH NEXT.                                            | PARTIAL                   | No measured performance evidence yet.                                                                                                  |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css                | Accessible labels, semantic navigation, and responsive styles implemented. Final keyboard and narrow-viewport observations not separately documented. | PARTIAL                   | Record actual accessibility and responsive observations.                                                                               |
| AC-001 / AC-010               | Catalog and automated checks      | All 17 authored automated regression cases passed.                                                                                                    | PARTIAL                   | Final-system acceptance remains open.                                                                                                  |

### Evidence Context

- Verification date: 2026-12-04.
- Environment: Windows, ASP.NET Core MVC, Development and Testing.
- Database: SQL Server Express LocalDB.
- .NET SDK: 10.0.400.
- Target framework: net10.0.
- EF Core: 10.0.13.
- Microsoft.AspNetCore.Mvc.Testing: 10.0.13.
- Automated test clock: Fixed UTC−04.
- Manual verification datasets: Original five-event Development dataset and private dataset containing 52 additional pagination practice Events.
- Build: PASS — 2.8 seconds.
- Automated tests: 17 discovered, 17 passed, 0 failed, 0 skipped.
- Test duration: 47.8 seconds.
- Direct-controller regression cases: 14 passed.
- HTTP integration cases: 3 passed.
- Commit reference: Pending Lesson 03 commit.

### Automated Verification

| Scenario                                 | Cases  | Result   |
| ---------------------------------------- | ------ | -------- |
| Public catalog eligibility and ordering  | 1      | PASS     |
| Details not-found behavior               | 1      | PASS     |
| Combined search and Category filtering   | 1      | PASS     |
| Allowed pagination sizes                 | 3      | PASS     |
| Page-number normalization                | 4      | PASS     |
| Invalid page-size rejection              | 3      | PASS     |
| Empty result normalization               | 1      | PASS     |
| HTTP request binding and error rendering | 3      | PASS     |
| **Total**                                | **17** | **PASS** |

The automated regression suite passed using isolated SQL Server databases.

### Manual Verification

| Scenario                                                  | Verification / Evidence                                                                             | Status                 |
| --------------------------------------------------------- | --------------------------------------------------------------------------------------------------- | ---------------------- |
| Original two-event public catalog                         | Original public catalog displayed successfully.                                                     | PASS                   |
| Search by title or location                               | Search results verified.                                                                            | PASS                   |
| Category filtering                                        | Category filter verified.                                                                           | PASS                   |
| Combined search and Category filtering                    | Checkpoint A completed.                                                                             | PASS                   |
| Empty results                                             | No-results presentation verified.                                                                   | PASS                   |
| Existing Details pages                                    | Existing Details pages verified.                                                                    | PASS                   |
| Fixed pagination                                          | Checkpoint B completed.                                                                             | PASS                   |
| Configurable pagination                                   | Configurable pagination checkpoint completed.                                                       | PASS                   |
| Allowed page sizes                                        | Page sizes 10, 25, and 50 verified.                                                                 | PASS                   |
| Invalid page-size error presentation                      | Controlled Invalid Page Size error observed.                                                        | PASS                   |
| Page-number normalization                                 | Pagination checkpoint and automated regression passed.                                              | PASS                   |
| First/Previous/Next/Last navigation and retained criteria | Individual browser results not separately documented.                                               | IMPLEMENTED—UNVERIFIED |
| Apply filters resets page to 1                            | Individual browser result not separately documented.                                                | IMPLEMENTED—UNVERIFIED |
| Clear retains page size                                   | Individual browser result not separately documented.                                                | IMPLEMENTED—UNVERIFIED |
| Keyboard navigation and visible focus                     | Previous accessibility checks passed; final interface verification not separately documented.       | PARTIAL                |
| Responsive interface                                      | Previous responsive checks passed; final interface verification not separately documented.          | PARTIAL                |
| Original Development catalog restored                     | Original two-event catalog verified after restoration.                                              | PASS                   |
| Isolated test database cleanup                            | Guarded fixture cleanup implemented; individual database cleanup outcomes not separately inspected. | IMPLEMENTED—UNVERIFIED |

### Query Verification Evidence

| Database Operation           | Observed Result                                           | Status |
| ---------------------------- | --------------------------------------------------------- | ------ |
| Public eligibility predicate | Published Events with future start times selected in SQL. | PASS   |
| Search predicate             | Parameterized title or location matching executed in SQL. | PASS   |
| Matching result count        | SQL COUNT executed before bounded retrieval.              | PASS   |
| Deterministic ordering       | SQL ORDER BY StartDateTime and Id observed.               | PASS   |
| Bounded retrieval            | SQL OFFSET and FETCH NEXT observed.                       | PASS   |
| Category choices             | Separate ordered Category query observed.                 | PASS   |
