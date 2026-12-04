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
| NFR-PER-002                   | Database query                    | Query inspection and bounded-row assertions passed. SQL logs show COUNT, ORDER BY, OFFSET, and FETCH NEXT.                                            | PARTIAL                   | No benchmark was run during the Lesson 03 checkpoint.                                                                                                  |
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
- Implementation commit: `7883e5a` — Lesson 03: Implemented and Verified. Evidence update: `cc4e133` — Lesson 03: Complete verification evidence.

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
- At this checkpoint, `CampusEventsDb` had five Events and recorded migration `20261204173508_InitialCemsCatalog`. SQL Server reported `is_disabled = 0` and `is_not_trusted = 0` for `CK_Events_StartBeforeEnd`, `CK_Events_CapacityPositive`, `FK_Events_Categories_CategoryId`, and `FK_Events_AspNetUsers_OrganizerId`. Both FKs reported `NO_ACTION`. No delete was attempted.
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
- `git diff --check` passed. At the time of this check, only `RTM.md` differed from implementation commit `7883e5a`. No untracked files were reported by Git.

---

## CEMS Lesson 4 — Working Traceability Evidence

Date: 2026-12-04
Branch / commit: `lesson-04` / `093e8ee` — Lesson 04: Implemented and Verified. Baseline `cc4e133`, with implementation commit `7883e5a` in its history.
Application / test target: net10.0
Database environment: SQL Server LocalDB; disposable populated upgrade copy, fresh legacy-conflict database, and fixture-owned SQL Server databases
Automated results: 25 discovered / 25 executed / 25 passed / 0 failed / 0 skipped
Manual observations: Edge over HTTPS on 2026-12-04; isolated browser sessions; 1280, 375, and 320 CSS px as applicable

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | PASS — valid POST redirected 302 to Events with confirmation while signed out. Duplicate and invalid submissions redisplayed the form with HTTP 200; SQL showed one public registration and zero elevated memberships. |
| FR-ACC-003–004 | Login and SignInManager | Valid and invalid credentials | PASS — valid POST redirected 302 and subsequent protected GET returned 200. Unknown-email and wrong-password POSTs both returned 200 with identical “Invalid login attempt.” feedback. |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | PASS — missing-token POST returned 400 and the session stayed active. Valid POST redirected 302 to Events; the next protected GET redirected to Login. |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | PASS — anonymous Participant GET redirected 302 to Login. Participant, Organizer, and Administrator each saw their own authenticated name. The test-only Organizer probe returned 403 to an ordinary account and 200 to an Organizer. |
| FR-ACC-007 | Local return URL processing | Local and external return URL | PASS — local Login POST redirected 302 to Participant; external return value redirected 302 to local Events. |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | PASS — disposable upgrade preserved the user key, Event references, and constraints. Development seeded exactly the two elevated memberships; a conflicting legacy Administrator email blocked provisioning. |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | PASS — classroom credentials were configured in the existing Development user-secrets store. Authenticated AccessDenied returned explanatory HTTP 403 HTML. A controlled Production failure returned generic HTTP 500 HTML without a stack trace or database details. |
| AC-002, AC-010 | Account and regression suites | HTTP, database and browser checks | PASS FOR LESSON SLICE — all 25 cases passed, including the eight added authentication cases and all 17 inherited cases. The HTTPS account and retained catalog scenarios passed. |

Migration upgrade: `20261204204059_AddIdentityAuthentication`. EF tooling, the Identity EF package, and EF Core use 10.0.13. Up adds 13 Identity account columns, six Identity tables, and the associated indexes. Down removes those additions. The populated copy retained one user, five Events, and three Categories. The `seed-organizer-001` key and display name were unchanged, and Events 1–5 retained their Organizer and Category foreign-key values. Both Event foreign keys retained `NO_ACTION`; both checks remained enabled and trusted. SQL showed an unchanged unique user primary key, a nonunique normalized-email index and a filtered unique normalized-username index. Legacy normalized username/email, password hash, security stamp, and concurrency stamp were initially NULL; required Boolean and failure-count fields defaulted to zero. Development seeding then populated normalized fields and password/security-stamp metadata, with Organizer and Administrator linked to their stable IDs. At the end of the disposable rehearsal, the original Development database still had only `InitialCemsCatalog`. The approved upgrade is recorded below.

### Automated Verification

| Verification | Observed result |
| --- | --- |
| `dotnet build` | PASS, 0 warnings, 0 errors. Final build after removal of temporary pagination code succeeded in 2.03 seconds. |
| `dotnet test --no-build --list-tests` | 25 cases across 16 methods: eight authentication HTTP methods and eight inherited methods. |
| `dotnet test --no-build --logger "console;verbosity=normal"` | 25 passed, 0 failed, 0 skipped, approximately 87 seconds. |
| Fixture cleanup | Post-suite LocalDB metadata showed zero fixture-owned databases. |

### Manual Verification

| Scenario | Observed evidence | Result |
| --- | --- | --- |
| Legacy Administrator email conflict | A different user ID with the configured address and an empty normalized email caused Development startup to abort before role provisioning. SQL showed zero roles and memberships. The conflict row was removed. | PASS |
| Required inputs, confirmation mismatch and password policy | Each Register POST returned 200 with validation feedback. SQL showed only the successful public registration. | PASS |
| Session and role navigation | Anonymous navigation exposed Register and Login. Authenticated sessions showed Participant and Logout; elevated labels matched membership. All three accounts saw their own identity and the protected-page message. | PASS |
| Form accessibility and responsive layout | Register and Login labels were associated with their inputs. Tab reached the inputs and submit buttons with visible focus. At 1280 and 375 CSS px, forms had no horizontal overflow and the Logout button remained visible for both elevated accounts. | PASS |
| Retained public catalog and Details | Signed-out and signed-in Events GET returned the same two eligible Events in order. Library plus Academic returned one match; Movie plus Social returned the empty state. Unsupported size 11 returned 400. Malformed, zero, negative, and above-range pages normalized. Published Details returned 200; Draft and missing IDs returned 404. | PASS |
| Retained pagination | With 52 practice Events and 54 public matches, sizes 10, 25, and 50 rendered 6, 3, and 2 pages. First, Previous, Next, and Last retained text, Category, and size. Filtered bounds and result ranges were correct. Apply filters reset to page 1 and Clear retained size. All four links were keyboard-focusable, and the pager wrapped at 320 CSS px without horizontal overflow. | PASS |
| Temporary data cleanup | The guarded cleanup removed 52 practice rows and left five Events in the verification copy. Both disposable Lesson 04 databases were removed. Before the approved original-database upgrade, a read-only check confirmed five Events owned by `seed-organizer-001` and only the original migration. | PASS |

The lesson's prose describes ten inherited catalog cases in one place. The actual Lesson 03 inventory contained 17 and was retained in full. The prescribed Lesson 02 automated seed regression remains recorded as not executed because its source was not supplied.

### Approved Upgrade of the Original Development Database

| Check | Observed result |
| --- | --- |
| Target and backup | SQL Server LocalDB reported `DB_NAME() = CampusEventsDb`. A copy-only backup with checksums was taken before the upgrade and passed `RESTORE VERIFYONLY WITH CHECKSUM`. The backup and pre-upgrade snapshots were saved outside the repository. |
| Baseline | User `seed-organizer-001` (Campus Events Office) owned Events 1–5. Their Category IDs were 1, 3, 2, 2, and 3, respectively. Categories were 1 Academic, 2 Social, and 3 Career. EF history contained only `20261204173508_InitialCemsCatalog`. |
| EF Core upgrade | The professor's database-update command ran with the pinned `dotnet-ef` 10.0.13 tool and a process-scoped Development connection targeting `CampusEventsDb`. History then contained `20261204173508_InitialCemsCatalog` and `20261204204059_AddIdentityAuthentication`. |
| Data and constraints | The pre/post-upgrade user, Event, and Category snapshots matched. All five Organizer and Category references also matched after Development provisioning. `CK_Events_CapacityPositive` and `CK_Events_StartBeforeEnd` retained their definitions and were enabled and trusted. Both Event foreign keys remained enabled and trusted with `NO_ACTION`. |
| Development provisioning | Startup used the configured user secrets. `seed-organizer-001` received Organizer and `seed-administrator-001` received Administrator. Both had normalized Identity fields, a password hash, and a security stamp. SQL showed one verification Participant with zero elevated memberships. |
| HTTPS account verification | Registration redirected 302 to Events with confirmation and left the visitor signed out. Login redirected 302 to the local Participant page, which returned 200 and displayed the authenticated identity. Missing-token logout returned 400 and preserved the session. Valid logout redirected 302 to Events, and the next Participant request redirected 302 to Login. Both elevated accounts also logged in and reached Participant over HTTPS. |
| Retained catalog | Events returned the same two eligible Events when signed out and signed in. Draft, Cancelled, and past Events were excluded. Published Details returned 200 and Draft Details returned 404. |
| Final build and tests | `dotnet build` passed in 1.44 seconds with 0 warnings and 0 errors. `dotnet test` passed all 25 cases in 82 seconds with 0 failures and 0 skipped. The post-suite LocalDB query found zero fixture-owned databases, and the original catalog still had all five Events. |

---

## Lesson 05 — Organizer Event Forms, Validation, and Ownership

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| `UC-005`, `FR-EVT-001–003` | `EventsController.Create`, `EventInputModel`, `Views/Events/Create.cshtml` | Valid authenticated POST returned 302 to Manage. SQL confirmed one new Draft, server-assigned owner and local creation time. Refresh left one matching row. | PARTIAL | Draft creation verified for this slice. Wider UC-005 management behavior remains tracked. |
| `FR-EVT-005`, `BR-AUT-002` | `EventsController.Manage`, `Views/Events/Manage.cshtml` | Anonymous GET challenged; Participant received AccessDenied and final 403; Organizer received 200. List included only the signed-in Organizer's five inherited Events across Draft, Published and Cancelled statuses. | VERIFIED FOR LESSON SLICE | An alternate Organizer was provisioned through Identity in the disposable database, and that Organizer's Draft was absent from Manage. |
| `FR-EVT-004`, `BR-EVT-001`, `BR-EVT-003–004` | `EventInputModel`, Category lookup, Create/Edit POST | Missing input, whitespace Title, reversed and equal chronology, zero capacity, and absent Category 9999 reached the server. Each invalid form POST returned 200 with validation feedback and no persisted changes. | PARTIAL | Validation of Draft Create and Edit verified. Later lifecycle and broader requirement coverage remain tracked. |
| `FR-EVT-006`, `BR-AUT-004` | `EventsController.Edit` GET/POST, `Views/Events/Edit.cshtml` | Owned Draft GET returned populated 200. Invalid Edit retained attempted values and persisted nothing. Valid Edit updated Title and Capacity. Missing, foreign, Published, and Cancelled GET/POST requests returned 404 with unchanged SQL snapshots. | PARTIAL | Wider FR-EVT-006 lifecycle scope remains tracked. |
| `NFR-SEC-003`, `NFR-REL-001–002` | Antiforgery filters, guarded assignments and EF Core saves | Tokenless Create and Logout POST returned 400. Forged protected fields did not override owner, status or creation time. Whole-row snapshots were identical after rejected requests. | VERIFIED FOR LESSON SLICE | Cross-feature security and reliability remain continuing obligations. |
| `NFR-USA-002`, `NFR-ACC-001–003`, `NFR-COM-002` | Organizer Razor views and `wwwroot/css/site.css` | Edge confirmed seven visible associated labels per form, field errors and a validation summary, preserved input, keyboard-reachable actions, and no horizontal overflow at 375 and 1280 CSS px. Shared CSS returned 200. | VERIFIED FOR LESSON SLICE | App outlines appeared when focus entered each date/time control. Edge's additional native subfield stop did not show the app-level outline on the outer input. |
| `FR-SRH-009`, `FR-ACC-001–007`, `AC-010` | Inherited catalog, Identity, `EventsControllerTests`, `OrganizerEventHttpTests`, and cumulative suite | HTTPS catalog and authentication regressions passed; all 36 automated cases passed. | PARTIAL | Retained catalog and account behavior verified. Final-system acceptance remains open. |

### Evidence Context

- Execution date: 2026-12-04. Branch: `lesson-05`. Commit: `6d380aa` — Lesson 05: Implemented and Verified. Previous baseline: `093e8ee`.
- Environment: Windows, net10.0, ASP.NET Core Development, Edge over local HTTPS, and SQL Server LocalDB. Organizer and Participant sessions were exercised separately; no classroom credential or authentication cookie was recorded.
- `dotnet build`: PASS, 0 warnings, 0 errors. `dotnet test --no-build --logger "console;verbosity=normal"`: 36 executed, 36 passed, 0 failed, 0 skipped; 2.0595 minutes reported by the runner (about 123.6 seconds).
- The original database had six Events before verification, including a pre-existing Workshop Draft at ID 6. Its duplicate was excluded only from the disposable copy. The disposable starting state for Create consisted of five inherited seed-owned Events and an independently owned Draft at ID 7.
- The original catalog retained IDs 1–6, all owned by `seed-organizer-001`, with unchanged Category references, title, status, schedule, and capacity. All mutations were confined to the verification database.

### Manual Verification Evidence

| Scenario | Observed result | Outcome |
| --- | --- | --- |
| Create validation | Disabled native submission blocking for the test forms. Browser network evidence showed real POSTs for missing Description, whitespace Title, End before Start, End equal to Start, Capacity 0, and Category 9999. SQL confirmed Category 9999 was absent. Each returned 200 with field feedback, a summary and retained valid values. All six baseline rows stayed unchanged. | PASS |
| Create, antiforgery and refresh | Tokenless POST returned 400 with no write. Valid POST supplied forged `OrganizerId`, `Status`, and `CreatedAt` and redirected 302 to Manage. SQL showed Draft ID 8, `seed-organizer-001`, Academic (ID 1), Engineering Hall, the supplied description, January 15, 2027 10:00–12:00, and capacity 40. Server `CreatedAt` was 2026-12-04 18:08:20.5270416 local, within the SQL clock readings bracketing the POST. Refresh returned 200, one matching Workshop, and seven total rows. | PASS |
| Owned Draft edit | GET returned 200 and all seven editable values. A changed Title with invalid chronology returned 200 with the attempted values and error. SQL was unchanged. Valid POST redirected 302 to Manage and updated ID 8 to “Lesson 05 Updated Workshop” and capacity 60. ID, owner, Draft status, CreatedAt and all other fields remained identical. | PASS |
| Edit rejection and ownership | Changed-target GET and authentic-token POST returned 404 for the foreign Draft (ID 7), owned Published Event (ID 1), owned Cancelled Event (ID 4), and missing ID 999999. Complete Event snapshots stayed identical. | PASS |
| Role and authentication regression | Anonymous Register returned 200; ordinary registration and valid login redirected. Incorrect credentials returned the generic error. Anonymous direct Manage/Create/Edit requests redirected 302 to Login. Participant requests redirected 302 to AccessDenied, then 403. Organizer navigation and the Organizer label appeared in the Organizer session. Participant GET returned 200 for the authenticated ordinary account. Logout GET returned 404, tokenless POST returned 400 and preserved the session, and valid POST redirected to Events followed by a Login challenge on Participant. | PASS |
| Browser and CSS | Manage, Create and Edit loaded over HTTPS. At 1280 and 375 CSS px, measured document widths were 1265 and 360 px. Manage showed readable definition-list metadata. Tab reached Create, Edit, each field, Save and Cancel, and Shift+Tab moved back with visible focus. Both forms had seven associated visible labels. Shared `site.css` returned 200 as `text/css`. | PASS |
| Public catalog | Baseline catalog showed only Library Research Night and Career Networking Lunch. The created Draft and missing Details returned 404; Published Details returned 200. Title and location searches, Category-only and combined filters, retained criteria, and the empty-result message passed. | PASS |
| Pagination regression | The guarded private dataset produced 54 public matches. All IDs across pages matched SQL ordering by StartDateTime and ID, including ties. Default size 10 and explicit 10, 25, 50 passed. First/Previous/Next/Last retained search, Category and size. Page 0, -3 and abc normalized to page 1; filtered 999 clamped to the last page. Sizes 11 and abc returned 400. Apply filters reset to page 1 and Clear retained page size 25 only. | PASS |
| Cleanup | The professor's guarded cleanup removed all 52 practice rows. The verification database was removed after checking its seven remaining rows and synthetic ownership. LocalDB showed zero Lesson 05 disposable databases and zero fixture-owned databases. Temporary startup code and process-scoped configuration were removed. | PASS |

---

## Lessons 01–05 Repository Compliance Audit

Date: 2026-12-04. Branch: `lesson-05`. Committed baseline: `6d380aa`. SRS v1.3.3 remains the approved baseline; CR-005 in v1.4.0 remains proposed.

### Lesson Checkpoints and Requirements

| Lesson | Source and existing evidence reviewed | Audit result |
| --- | --- | --- |
| 01 | Relative solution/project structure, MVC routing, initial Events View and controller, shared layout/CSS, and the one historical controller test at `24fd79b`. | Initial scope and recorded evidence consistent. The temporary title and its test were superseded by Lesson 02. |
| 02 | Domain mapping, initial migration, retained checks and restricted foreign keys, resilient Development seeding, catalog and Details, migration-backed test fixture. | Verified behavior retained. The prescribed automated seed regression remains NOT EXECUTED because its source was not supplied. All three documented manual seed scenarios remain PASS. |
| 03 | Search and Category predicates, count, bounded ordering, page-size/error handling, pagination links, and controller/HTTP tests. | FR-SRH-001–003 and FR-SRH-005–009 verified for the current catalog slice; FR-SRH-004 remains partial and FR-SRH-008 remains deferred. Executed SQL re-confirmed NFR-PER-002 for public paging. |
| 04 | Identity schema, Identity services and middleware, account actions, trusted-only roles, antiforgery, safe return URLs, and legacy conflict checks. | Account behavior verified for the current slice, including protected Participant access. Full FR-ACC-006 coverage depends on later protected workflows. Prior migration/provisioning evidence retained. |
| 05 | Role and owner scopes, allowlisted input, Draft creation and eligible Edit, validation, guarded assignments, denial responses, and Organizer HTTP tests. | FR-EVT-001–003 and FR-EVT-005 verified for their Lesson 05 behaviors. FR-EVT-004 and FR-EVT-006, UC-005 and final acceptance remain partial as applicable. No required current-lesson implementation discrepancy identified. |

Publication, cancellation, draft deletion, Event registration/capacity, Organizer registration oversight and Administrator workflows remain deferred. Final AC-005, AC-010, and AC-011 cover behavior beyond this checkpoint, and AC-012 requires deployment. The README now documents the local setup needed for AC-013.

### Reproducibility and Repository Hygiene

| Verification | Result |
| --- | --- |
| Public committed baseline | Anonymous HTTPS clone of `origin/lesson-05` into a disposable folder resolved to `6d380aa`. Restore succeeded, build reported 0 warnings and 0 errors, and the suite passed all 36 cases, 0 failed and 0 skipped, in 2.1025 minutes (about 126.2 seconds). |
| Corrected working tree | Separate `dotnet restore`, `dotnet build`, and `dotnet test --no-build --logger "console;verbosity=normal"` succeeded. Build reported 0 warnings and 0 errors. All 36 cases passed, 0 failed and 0 skipped, in 1.9659 minutes (about 118.0 seconds). These unstaged documentation and ignore-rule changes were outside the cloned baseline. |
| Project configuration | Both projects target net10.0. The solution, project reference, and test-host content roots are relative to the solution tree. EF Core, Identity EF integration, MVC testing and the local EF tool use 10.0.13. Both migrations applied on the disposable database. |
| Tracked files and available history | Reviewed 93 distinct reachable Git blobs. No actual classroom passwords, connection credentials, tokens, cookies, private keys, production secrets, real participant data, databases, generated build folders, or temporary verification artifacts were found in the audited history. Literal test credentials belong to isolated synthetic accounts. |
| Ignore rules and cleanup | Added SQL Server backup, log-backup and export suffixes to `.gitignore`. Git verified the exclusions. LocalDB showed zero fixture-owned and zero audit databases after cleanup. No writes were made to `CampusEventsDb`. |

### Browser Compatibility and Performance

- Browser availability: Microsoft Edge 158.0.4370.45 was installed; Chrome and Firefox were absent from the checked installation paths and registry. Prior Edge observations remain in the lesson sections. Fresh audit checks ran in Brave 158.1.100.62 (Chromium 158.0.8127.108) on 2026-12-04 over local HTTPS. Home/Privacy, browse, title/location search, Category filtering, paginated navigation with retained criteria, Published Details, registration, login, logout, protected Participant access, Organizer Manage, invalid Create feedback with retained Title, valid Create/Edit, and associated labels passed. Keyboard focus and lack of horizontal overflow were observed at 375 and 1280 CSS px. This adds a second Chromium-based browser; acceptance with the course-approved browser set remains open under NFR-COM-001.
- Performance environment: Windows, .NET SDK 10.0.400, Development, SQL Server LocalDB, and the committed application at `6d380aa`. The disposable dataset had 500 Events, 402 Published/upcoming, and no Event registrations. Each route received three warmups and 20 sequential local HTTPS requests; curl measured elapsed time through receipt of the full HTML response. All timed responses were HTTP 200. EF command logs showed eligibility and text/Category filtering, `COUNT(*)`, `ORDER BY StartDateTime, Id`, and `OFFSET … FETCH NEXT`.

| Route | Median | p95 | Max | Evidence |
| --- | --- | --- | --- | --- |
| Public browse, default size | 11.8 ms | 17.9 ms | 24.3 ms | PARTIAL — NFR-PER-001 |
| Filtered browse, page 8, size 25 | 13.2 ms | 14.8 ms | 17.3 ms | PARTIAL — NFR-PER-001 |
| Published Details | 10.2 ms | 16.3 ms | 24.4 ms | PARTIAL — NFR-PER-001 |

The timings cover local HTML requests before the browser verification created an extra Draft. The final performance scenario still requires up to 2,000 current registrations and the approved environment.

### Capstone Rubric Checkpoint

The public repository has the solution, source, ignore rules, EF migrations, the test project, one cumulative root RTM, and incremental lesson history. The README now covers reproducible local setup and test execution. GitHub still advertises `lesson-01` as the default branch; point it at the completed application branch before final submission. Remaining submission work includes a completed RTM, CI and CD workflows, deployment and a working README deployment URL, fresh clone verification on the final submission branch, the deployed demo video and the code-walkthrough video.
