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
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | LocalDB metadata confirmed enabled, trusted date and capacity checks and the Event–Category FK. | VERIFIED FOR LESSON SLICE | Read-only metadata inspection of CampusEventsDb. |
| BR-CAT-001                                      | Category relational mapping                                            | Category-name uniqueness scenario deferred.                                                                                                                                                                         | DEFERRED               | Remaining acceptance behavior: case-insensitive Category-name uniqueness.                                                                                                  |
| BR-CAT-002 | Event–Category restricted-delete mapping | EF configures DeleteBehavior.Restrict. The applied Event–Category FK is enabled and trusted and reports NO_ACTION. | VERIFIED FOR LESSON SLICE | Verified from EF configuration and SQL metadata. |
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
| Prescribed automated seed regression | NOT EXECUTED |

The two executed controller regression tests passed against isolated SQL Server databases.

### Migration and Database Verification Evidence

| Implementation / Artifact                           | Verification / Evidence                                                                                              | Status                 |
| --------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------- | ---------------------- |
| `CK_Events_StartBeforeEnd`                          | Source and migration inspection confirmed `[StartDateTime] < [EndDateTime]`.                                         | PASS                   |
| `CK_Events_CapacityPositive`                        | Source and migration inspection confirmed `[Capacity] > 0`.                                                          | PASS                   |
| `FK_Events_Categories_CategoryId`                   | Source and migration inspection confirmed the Event–Category foreign key and restricted deletion.                    | PASS                   |
| `FK_Events_AspNetUsers_OrganizerId`                 | Source and migration inspection confirmed the Event–Organizer foreign key and restricted deletion.                   | PASS                   |
| `InitialCemsCatalog`                                | Migration applied successfully to SQL Server LocalDB.                                                                | PASS                   |
| Applied database check constraints and foreign keys | Both checks and both foreign keys are enabled and trusted in CampusEventsDb. Both foreign keys report NO_ACTION. | PASS |
| `DbInitializer.SeedAsync`                           | Source inspection confirmed independent initialization of the seed Organizer, Categories, and missing sample Events. | PASS                   |
| Seed resilience and partial-data verification | All three manual scenarios passed in separately migrated databases. The prescribed automated source was unavailable. | PASS (MANUAL) |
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
| FR-SRH-007                    | Index empty state                 | Zero-match assertion passed; browser no-results presentation verified.                                                                                | VERIFIED FOR LESSON SLICE | Edge observed HTTP 200 for zero matches, with no result range or pager.                                              |
| FR-SRH-009 | Count, bounds, and navigation | Controller regressions passed. Edge verified sizes 10/25/50, all four links, filtered bounds, result ranges, and retention of search, Category, and size. | VERIFIED FOR LESSON SLICE | Verified against the private 52-Event practice dataset. |
| SRS §11                       | Page normalization                | Boundary tests and malformed GET requests passed.                                                                                                     | VERIFIED FOR LESSON SLICE | First, last, and empty page policies verified; unsupported page sizes return HTTP 400.                                                 |
| NFR-PER-002                   | Database query                    | Query inspection and bounded-row assertions passed. SQL logs show COUNT, ORDER BY, OFFSET, and FETCH NEXT.                                            | PARTIAL                   | No benchmark evidence yet.                                                                                                  |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css | Edge verified associated labels, keyboard focus and activation, and responsive pager layout at 1280, 375, and 320 CSS px. | VERIFIED FOR LESSON SLICE | Evidence covers the Lesson 03 public catalog. |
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
- Commit reference: `7883e5a` — Lesson 03: Implemented and Verified.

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
| First/Previous/Next/Last navigation and retained criteria | Edge followed all four links. Search text, Academic Category, and size 25 were retained in URLs and form controls. | PASS |
| Apply filters resets page to 1 | From filtered page 2 of 3, changing search to Library and submitting omitted page and showed Page 1 of 1 with one result. | PASS |
| Clear retains page size | From the Library/Academic result, Clear requested /Events?pageSize=25 and showed Page 1 of 3, results 1–25 of 54. | PASS |
| Keyboard navigation and visible focus | Tab reached filter controls, Details links, and First/Previous/Next/Last. All four pager links showed a solid 3 px focus outline; Enter on Last opened page 3. | PASS |
| Responsive interface | All links fit at 1280 and 375 CSS px. Last wrapped to a second row at 320 CSS px. No horizontal overflow. | PASS |
| Original Development catalog restored                     | Original two-event catalog verified after restoration.                                              | PASS                   |
| Isolated test database cleanup | Post-suite sys.databases inspection found zero CemsL02Test_ databases. Per-test outcomes were not logged. | PASS (post-suite) |

### Query Verification Evidence

| Database Operation           | Observed Result                                           | Status |
| ---------------------------- | --------------------------------------------------------- | ------ |
| Public eligibility predicate | Published Events with future start times selected in SQL. | PASS   |
| Search predicate             | Parameterized title or location matching executed in SQL. | PASS   |
| Matching result count        | SQL COUNT executed before bounded retrieval.              | PASS   |
| Deterministic ordering       | SQL ORDER BY StartDateTime and Id observed.               | PASS   |
| Bounded retrieval            | SQL OFFSET and FETCH NEXT observed.                       | PASS   |
| Category choices             | Separate ordered Category query observed.                 | PASS   |

### Follow-up Verification on Lesson 03

- The build succeeded outside the sandbox with 0 warnings and 0 errors. The isolated SQL Server suite passed 17 of 17 in 48 seconds with 0 failures and 0 skipped. Read-only connectivity to the original `CampusEventsDb` succeeded.
- `CampusEventsDb` has five Events and records migration `20261204173508_InitialCemsCatalog`. SQL Server reported `is_disabled = 0` and `is_not_trusted = 0` for `CK_Events_StartBeforeEnd`, `CK_Events_CapacityPositive`, `FK_Events_Categories_CategoryId`, and `FK_Events_AspNetUsers_OrganizerId`. Both FKs reported `NO_ACTION`. No delete was attempted.
- Headless Edge used `CampusEventsL03Pagination` in the Testing environment with Development seeding disabled. The HTTP-only app logged that the HTTPS redirect port could not be determined.
- `/Events` returned HTTP 200 with Library Research Night followed by Career Networking Lunch and “Showing 1–2 of 2 events.” Search Library, Academic alone, and Library plus Academic returned only Library Research Night. Student Center returned only Career Networking Lunch. Social, Movie, Library plus Career, and an unmatched search returned HTTP 200 with the empty state and no pager. The existing `CampusEventsL02EmptyCheck` also returned HTTP 200 with zero cards and no pager.
- Details IDs 1 and 2 returned HTTP 200. Draft ID 3 and missing ID 999999 returned HTTP 404 with Event Not Found. `/Events/NoSuchAction` returned HTTP 404. `/css/site.css` returned HTTP 200 as `text/css`.
- Sizes 10 (default), 25 and 50 rendered the baseline. Explicit sizes 0, -10, 37, abc and 1000000 returned HTTP 400 with Invalid Page Size. Page values 0, -3, abc and filtered 999 rendered Page 1 of 1. Multi-page clamping was subsequently verified with the practice dataset.
- EF Core command logs showed parameterized eligibility and title/location predicates, `COUNT(*)`, `ORDER BY StartDateTime, Id`, `OFFSET … FETCH NEXT`, a separate Category query and Details joins to Categories and AspNetUsers.
- Edge confirmed the three programmatically associated filter labels, H1–H2–H3 catalog heading order, and seven label/value pairs in the Details definition list. Catalog controls measured 43–44 CSS px high at 375 px.

### Course Document Differences

- Revised Lesson 02 requires a three-case Development seed regression. Lesson 03 lists 17 authored cases and omits that regression.
- Lesson 02 specifies “There are no upcoming published events to display.” The running Lesson 03 view displays “No published upcoming events match your current criteria.”
- The Capstone rubric names Lessons 1–9 while requiring deployed CI/CD evidence. Lesson 10 provides the deployment workflow. The SRS identifies 1.3.3 as approved and CR-005 in 1.4.0 as pending.

### Lesson 02 Development Seed Resilience Follow-up

| Disposable database scenario | SQL evidence after each of two Development startups | Status |
| --- | --- | --- |
| Fresh empty database | Three Categories (Academic, Career, Social), one Organizer, and five distinct seed-owned Events. Identical persisted snapshot after the second startup. | PASS |
| Existing unrelated Event and Academic Category | Three Categories, two Organizers, five seed-owned Events and one unrelated Event. Existing Event fields, Academic ID and owner were retained. The second snapshot was identical. | PASS |
| Existing Library Research Night under the seed Organizer | The existing sample kept its ID, description, location, dates, capacity 37, Draft status, Category and owner. Four other samples were added. Three Categories and five seed-owned Events remained identical after the second startup. | PASS |

Each database received the existing migration before setup. Read-only SQL queries checked sample titles, Category membership, ownership, counts, and new sample capacities/statuses. All three disposable databases were removed. The prescribed automated seed regression was not executed because its source was not supplied.

### Lesson 03 Multi-Page Browser Verification

| Request or action | Observed result | Status |
| --- | --- | --- |
| Size 10, pages 1 and 6 | HTTP 200. Page 1 of 6 showed 1–10 of 54 and Next/Last. Page 6 of 6 showed 51–54 of 54 and First/Previous. | PASS |
| Size 25, pages 2 and 3 | HTTP 200. Page 2 of 3 showed 26–50 of 54 and all four links. Page 3 of 3 showed 51–54 of 54 and First/Previous. | PASS |
| Size 50, page 2 | HTTP 200. Page 2 of 2 showed 51–54 of 54 and First/Previous. | PASS |
| Filtered Next → Last → Previous → First | HTTP 200 throughout. Search Pagination Practice Workshop, Academic and size 25 persisted. Ranges were 26–50, 51–52, 26–50 and 1–25 of 52. | PASS |
| Filtered `page=999` | HTTP 200. Practice search plus Academic at size 10 clamped to page 6 of 6 and showed 51–52 of 52. Library plus Academic clamped to page 1 of 1. | PASS |
| Apply filters from displayed page 2; Clear | Applying Library omitted `page`, kept Academic and size 25, and showed 1 of 1 matching Event on page 1. Clear retained size 25 and showed 1–25 of 54 on page 1 of 3. | PASS |
| Keyboard and responsive pager | Tab focused all four links in order, each with a solid 3 px outline. Enter on Last opened the final filtered page. Links measured about 43.6 CSS px high, fit at 1280 and 375 px, and wrapped at 320 px with no horizontal overflow. | PASS |
| Guarded practice cleanup | The professor's guard matched 52 rows. After cleanup, the private database contained five baseline Events, zero practice Events, and one applied migration. Temporary source edits were restored and the database override only applied to the verification process. | PASS |

### Final Verification After Cleanup

- `dotnet build` succeeded in 2.41 seconds with 0 warnings and 0 errors.
- `dotnet test` passed all 17 discovered cases in 47 seconds with 0 failures and 0 skipped.
- Post-suite SQL inspection confirmed zero isolated test databases and zero manual seed databases. The original catalog still has five Events. The private pagination catalog has five Events, zero practice records and one applied migration.
- `git diff --check` passed. Only `RTM.md` differs from the Lesson 03 commit. No untracked files were reported by Git.
