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

| Requirement / Reference                         | Implementation / Artifact                                              | Verification / Evidence                                                                                            | Status                    | Notes                                                                                                                                                                      |
| ----------------------------------------------- | ---------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ | ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| UC-001                                          | `EventsController.Index`, `Details`; Events Razor Views                | Catalog and Details browser scenarios passed.                                                                      | PARTIAL                   | Public catalog and Details retrieval are implemented. Remaining acceptance behavior at this lesson: search, Category filtering, pagination, and registration availability. |
| FR-SRH-001 / BR-EVT-005                         | `EventsController.Index`; `Views/Events/Index.cshtml`                  | Migrated SQL Server catalog test passed; public-list browser observation passed.                                   | VERIFIED                  | The public catalog query uses the Published/upcoming predicate.                                                                                                            |
| FR-SRH-002                                      | `EventsController.Index`                                               | Ordering assertion passed; chronological order observed.                                                           | VERIFIED                  | Chronological order and ID tie-breaker are implemented.                                                                                                                    |
| FR-SRH-003                                      | `EventsController.Details`; `Views/Events/Details.cshtml`              | Required manual Published Details browser scenario passed; automated Draft/missing-ID 404 test passed.             | VERIFIED                  | Details and controlled missing-resource response are implemented.                                                                                                          |
| FR-SRH-004                                      | `Views/Events/Details.cshtml`                                          | Displayed Event fields and configured capacity verified.                                                           | PARTIAL                   | Current availability requires the active-registration count.                                                                                                               |
| FR-SRH-008                                      | Published-only `Details` query                                         | Direct-link Cancelled Event scenario deferred.                                                                     | DEFERRED                  | Remaining acceptance behavior: direct Details access to previously Published Cancelled Events with their cancelled status visible.                                         |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004            | `ApplicationDbContext`; `InitialCemsCatalog` migration                 | LocalDB metadata confirmed enabled, trusted date and capacity checks and the Event–Category FK.                    | VERIFIED FOR LESSON SLICE | Read-only metadata inspection of CampusEventsDb.                                                                                                                           |
| BR-CAT-001                                      | Category relational mapping                                            | Category-name uniqueness scenario deferred.                                                                        | DEFERRED                  | Remaining acceptance behavior: case-insensitive Category-name uniqueness.                                                                                                  |
| BR-CAT-002                                      | Event–Category restricted-delete mapping                               | EF configures DeleteBehavior.Restrict. The applied Event–Category FK is enabled and trusted and reports NO_ACTION. | VERIFIED FOR LESSON SLICE | Verified from EF configuration and SQL metadata.                                                                                                                           |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration and 404 handling; `Views/Events`; `wwwroot/css/site.css` | Keyboard/focus inspection, error-page observation, and responsive viewport checks passed.                          | PARTIAL                   | Security, accessibility, and responsive behavior require environment-specific observations.                                                                                |
| NFR-PER-001–002                                 | Composed public query in `EventsController.Index`                      | Generated SQL and executed database-command logs inspected.                                                        | PARTIAL                   | Eligibility is evaluated in SQL, but result count remains unbounded in this lesson.                                                                                        |
| AC-001 / AC-005 / AC-008–011 / AC-013           | Relational models, queries, migrations, tests, and setup workflow      | Successful migration, application restart, automated tests, browser checks, and repository updates recorded.       | PARTIAL                   | Record requirements individually as their related workflows and checks are completed.                                                                                      |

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

The catalog showed Library Research Night followed by Career Networking Lunch. Draft, Cancelled and past Published Events remained persisted and were excluded. Published Details showed the stored fields and relationships. A restart retained the existing rows.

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

| Test                                                       | Result       |
| ---------------------------------------------------------- | ------------ |
| `Index_ReturnsPublishedUpcomingEventsInChronologicalOrder` | PASS         |
| `Details_DraftOrMissing_ReturnsEventNotFoundWith404`       | PASS         |
| Prescribed automated seed regression                       | NOT EXECUTED |

Both controller cases used isolated, migrated SQL Server databases.

### Migration and Database Verification Evidence

| Implementation / Artifact                           | Verification / Evidence                                                                                              | Status        |
| --------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------- | ------------- |
| `CK_Events_StartBeforeEnd`                          | Source and migration inspection confirmed `[StartDateTime] < [EndDateTime]`.                                         | PASS          |
| `CK_Events_CapacityPositive`                        | Source and migration inspection confirmed `[Capacity] > 0`.                                                          | PASS          |
| `FK_Events_Categories_CategoryId`                   | Source and migration inspection confirmed the Event–Category foreign key and restricted deletion.                    | PASS          |
| `FK_Events_AspNetUsers_OrganizerId`                 | Source and migration inspection confirmed the Event–Organizer foreign key and restricted deletion.                   | PASS          |
| `InitialCemsCatalog`                                | Migration applied successfully to SQL Server LocalDB.                                                                | PASS          |
| Applied database check constraints and foreign keys | Both checks and both foreign keys are enabled and trusted in CampusEventsDb. Both foreign keys report NO_ACTION.     | PASS          |
| `DbInitializer.SeedAsync`                           | Source inspection confirmed independent initialization of the seed Organizer, Categories, and missing sample Events. | PASS          |
| Seed resilience and partial-data verification       | All three manual scenarios passed in separately migrated databases; see Development Seed Resilience.                 | PASS (MANUAL) |
| `IsolatedSqlServerDatabase`                         | Source inspection confirmed migration-backed isolated database creation and guarded fixture-owned database cleanup.  | PASS          |

The source inspection used `lesson-02` on 2026-12-04. Applied-schema checks used the migrated LocalDB database.

### Development Seed Resilience

| Disposable database scenario                             | SQL evidence after each of two Development startups                                                                                                                                                                                   | Status |
| -------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------ |
| Fresh empty database                                     | Three Categories (Academic, Career, Social), one Organizer, and five distinct seed-owned Events. Identical persisted snapshot after the second startup.                                                                               | PASS   |
| Existing unrelated Event and Academic Category           | Three Categories, two Organizers, five seed-owned Events and one unrelated Event. Existing Event fields, Academic ID and owner were retained. The second snapshot was identical.                                                      | PASS   |
| Existing Library Research Night under the seed Organizer | The existing sample kept its ID, description, location, dates, capacity 37, Draft status, Category and owner. Four other samples were added. Three Categories and five seed-owned Events remained identical after the second startup. | PASS   |

Each database received the existing migration before setup. Read-only SQL queries checked sample titles, Category membership, ownership, counts, and new sample capacities/statuses. All three disposable databases were removed. The prescribed automated seed regression was not executed because its source was not supplied.

---

## Lesson 03 — Search, Filtering, Pagination, and View-Specific Models

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference       | Implementation / Artifact         | Verification / Evidence                                                                                                                                   | Status                    | Notes                                                                                           |
| ----------------------------- | --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | ----------------------------------------------------------------------------------------------- |
| UC-001                        | Events Index and retained Details | Browser catalog, search, Category filtering, pagination, and Details scenarios completed.                                                                 | PARTIAL                   | Registration availability and Cancelled Details remain open.                                    |
| FR-SRH-001–002                | EventsController.Index            | SQL Server eligibility and ordering regression passed.                                                                                                    | VERIFIED FOR LESSON SLICE | Retained baseline; regression output recorded.                                                  |
| FR-SRH-003                    | Details action and View           | Details 404 regression passed; existing Details page verified.                                                                                            | VERIFIED FOR LESSON SLICE | Retained behavior verified.                                                                     |
| FR-SRH-004 / FR-SRH-008       | Details scope                     | Availability and Cancelled direct-link behavior pending.                                                                                                  | PARTIAL                   | Complete availability calculations and previously Published Cancelled-event Details visibility. |
| FR-SRH-005–006                | Index predicates and GET form     | Combined-filter regression passed; browser search and Category filtering verified.                                                                        | VERIFIED FOR LESSON SLICE | Intersection and public eligibility verified.                                                   |
| FR-SRH-007                    | Index empty state                 | Zero-match assertion passed; browser no-results presentation verified.                                                                                    | VERIFIED FOR LESSON SLICE | Edge observed HTTP 200 for zero matches, with no result range or pager.                         |
| FR-SRH-009                    | Count, bounds, and navigation     | Controller regressions passed. Edge verified sizes 10/25/50, all four links, filtered bounds, result ranges, and retention of search, Category, and size. | VERIFIED FOR LESSON SLICE | Verified against the private 52-Event practice dataset.                                         |
| SRS §11                       | Page normalization                | Boundary tests and malformed GET requests passed.                                                                                                         | VERIFIED FOR LESSON SLICE | First, last, and empty page policies verified; unsupported page sizes return HTTP 400.          |
| NFR-PER-002                   | Database query                    | Query inspection and bounded-row assertions passed. SQL logs show COUNT, ORDER BY, OFFSET, and FETCH NEXT.                                                | PARTIAL                   | Bounded retrieval verified. Formal performance measurements remain deferred.                    |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and site.css                | Edge verified associated labels, keyboard focus and activation, and responsive pager layout at 1280, 375, and 320 CSS px.                                 | VERIFIED FOR LESSON SLICE | Evidence covers the Lesson 03 public catalog.                                                   |
| AC-001 / AC-010               | Catalog and automated checks      | All 17 authored automated regression cases passed.                                                                                                        | PARTIAL                   | Final-system acceptance remains open.                                                           |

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

| Scenario                               | Verification / Evidence                                | Status |
| -------------------------------------- | ------------------------------------------------------ | ------ |
| Original two-event public catalog      | Original public catalog displayed successfully.        | PASS   |
| Search by title or location            | Search results verified.                               | PASS   |
| Category filtering                     | Category filter verified.                              | PASS   |
| Combined search and Category filtering | Checkpoint A completed.                                | PASS   |
| Empty results                          | No-results presentation verified.                      | PASS   |
| Existing Details pages                 | Existing Details pages verified.                       | PASS   |
| Fixed pagination                       | Checkpoint B completed.                                | PASS   |
| Allowed page sizes                     | Page sizes 10, 25, and 50 verified.                    | PASS   |
| Invalid page-size error presentation   | Controlled Invalid Page Size error observed.           | PASS   |
| Page-number normalization              | Pagination checkpoint and automated regression passed. | PASS   |
| Original Development catalog restored  | Original two-event catalog verified after restoration. | PASS   |

### Query Verification Evidence

| Database Operation           | Observed Result                                           | Status |
| ---------------------------- | --------------------------------------------------------- | ------ |
| Public eligibility predicate | Published Events with future start times selected in SQL. | PASS   |
| Search predicate             | Parameterized title or location matching executed in SQL. | PASS   |
| Matching result count        | SQL COUNT executed before bounded retrieval.              | PASS   |
| Deterministic ordering       | SQL ORDER BY StartDateTime and Id observed.               | PASS   |
| Bounded retrieval            | SQL OFFSET and FETCH NEXT observed.                       | PASS   |
| Category choices             | Separate ordered Category query observed.                 | PASS   |

### Browser Requests and Paging Evidence

The five-Event dataset returned HTTP 200 and “Showing 1–2 of 2 events.” Library, Academic alone, and Library plus Academic returned Library Research Night. Student Center returned Career Networking Lunch. Social, Movie, Library plus Career, and unmatched text produced the empty message without a pager. The separate empty catalog returned 200 with zero cards. Published Details IDs 1 and 2 returned 200; Draft ID 3 and missing ID 999999 returned Event Not Found with 404.

| Request or check                | Observed result                                                                                                                                                                                                                                                                               |
| ------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Size 10, pages 1 and 6          | HTTP 200; 1–10 and 51–54 of 54. First page showed Next/Last; last page showed First/Previous.                                                                                                                                                                                                 |
| Size 25, pages 2 and 3          | HTTP 200; 26–50 and 51–54 of 54. Page 2 showed all four links.                                                                                                                                                                                                                                |
| Size 50, page 2                 | HTTP 200; 51–54 of 54, with First/Previous.                                                                                                                                                                                                                                                   |
| Filtered navigation             | First/Previous/Next/Last retained search, Academic Category and size 25. The filtered total was 52; visible ranges were 1–25, 26–50 and 51–52.                                                                                                                                                |
| Out-of-range and malformed page | Zero, negative and malformed values normalized to page 1. Filtered 999 clamped to page 6 of 6 for the practice search at size 10 and page 1 of 1 for Library.                                                                                                                                 |
| Explicit invalid size           | Values 0, -10, 37, abc and 1000000 returned 400 with Invalid Page Size.                                                                                                                                                                                                                       |
| Apply filters and Clear         | Applying Library from page 2 reset to page 1 of 1. Clear removed search and Category, retained size 25 and showed 1–25 of 54 on page 1.                                                                                                                                                       |
| Accessibility and layout        | Associated labels, H1–H2–H3 order and seven Details definition pairs were observed. Tab reached filters, Details and all pager links with a 3 px outline; Enter activated Last. Catalog, Details and error views fit at 375/1280 px; pager wrapped at 320 px. CSS returned 200 as `text/css`. |

Edge used LocalDB with Development seeding disabled for the follow-up baseline check; the HTTP-only host logged that no HTTPS redirect port was configured. The practice run used the private Development database. Guarded cleanup removed the 52 practice rows, leaving five Events, two public results and one applied migration. The post-cleanup build passed in 2.41 seconds and all 17 tests passed again in 47 seconds. Post-suite SQL inspection found zero fixture-owned databases; individual cleanup outcomes were not logged.

---

## CEMS Lesson 4 — Working Traceability Evidence

Date: 2026-12-04  
Branch / commit: `lesson-04` / `093e8ee` — Lesson 04: Implemented and Verified. Baseline `cc4e133`, with implementation commit `7883e5a` in its history.  
Application / test target: net10.0  
Database environment: SQL Server LocalDB; disposable populated upgrade copy, fresh legacy-conflict database, and fixture-owned SQL Server databases  
Automated results: 25 discovered / 25 executed / 25 passed / 0 failed / 0 skipped  
Manual observations: Edge over HTTPS on 2026-12-04; isolated browser sessions; 1280, 375, and 320 CSS px as applicable

| SRS reference                      | Implementation                     | Check                             | Result                                                                                                                                                                                                                                                                |
| ---------------------------------- | ---------------------------------- | --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| UC-002, FR-ACC-001–002             | Register action and Identity store | Registration and duplicate email  | PASS — registration, duplicate rejection and validation; see Manual Verification.                                                                                                                                                                                     |
| FR-ACC-003–004                     | Login and SignInManager            | Valid and invalid credentials     | PASS — valid login and identical generic feedback for unknown email and wrong password.                                                                                                                                                                               |
| FR-ACC-005, NFR-SEC-003            | Logout POST                        | Logout and CSRF protection        | PASS — tokenless POST returned 400; valid logout ended the session.                                                                                                                                                                                                   |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints                | Anonymous and role access         | PASS — anonymous Participant GET redirected 302 to Login. Participant, Organizer, and Administrator each saw their own authenticated name. The test-only Organizer probe returned 403 to an ordinary account and 200 to an Organizer.                                 |
| FR-ACC-007                         | Local return URL processing        | Local and external return URL     | PASS — local Login POST redirected 302 to Participant; external return value redirected 302 to local Events.                                                                                                                                                          |
| NFR-SEC-001–002                    | Identity configuration and roles   | Migration and protected access    | PASS — owner keys and constraints preserved. Trusted memberships seeded; legacy email conflict blocked provisioning.                                                                                                                                                  |
| NFR-SEC-004–005                    | Secrets and safe error responses   | Source review and UI errors       | PASS — classroom credentials were configured in the existing Development user-secrets store. Authenticated AccessDenied returned explanatory HTTP 403 HTML. A controlled Production failure returned generic HTTP 500 HTML without a stack trace or database details. |
| AC-002, AC-010                     | Account and regression suites      | HTTP, database and browser checks | PASS FOR LESSON SLICE — authentication and retained catalog checks passed; see automated and manual evidence.                                                                                                                                                         |

Migration upgrade: `20261204204059_AddIdentityAuthentication`.

- Schema: EF tooling, the Identity EF package, and EF Core use 10.0.13. Up adds 13 Identity account columns, six Identity tables, and the associated indexes. Down removes those additions.
- Disposable upgrade: The populated copy retained one user, five Events, and three Categories. The `seed-organizer-001` key and display name were unchanged, and Events 1–5 retained their Organizer and Category foreign-key values. Both Event foreign keys retained `NO_ACTION`; both checks remained enabled and trusted.
- Identity fields and indexes: SQL showed an unchanged unique user primary key, a nonunique normalized-email index and a filtered unique normalized-username index. Legacy normalized username/email, password hash, security stamp, and concurrency stamp were initially NULL; required Boolean and failure-count fields defaulted to zero. Development seeding then populated normalized fields and password/security-stamp metadata, with Organizer and Administrator linked to their stable IDs. At the end of the disposable rehearsal, the original Development database still had only `InitialCemsCatalog`. The approved upgrade is recorded below.

### Automated Verification

| Verification                                                 | Observed result                                                                                               |
| ------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------- |
| `dotnet build`                                               | PASS, 0 warnings, 0 errors. Final build after removal of temporary pagination code succeeded in 2.03 seconds. |
| `dotnet test --no-build --list-tests`                        | 25 cases across 16 methods: eight authentication HTTP methods and eight inherited methods.                    |
| `dotnet test --no-build --logger "console;verbosity=normal"` | 25 passed, 0 failed, 0 skipped, approximately 87 seconds.                                                     |
| Fixture cleanup                                              | Post-suite LocalDB metadata showed zero fixture-owned databases.                                              |

### Manual Verification

| Scenario                                                   | Observed evidence                                                                                                                                                                                                                                                                                                                                                                  | Result |
| ---------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------ |
| Registration and duplicate identity                        | Valid POST returned 302 to Events with confirmation and remained signed out. Duplicate POST returned 200 with feedback. SQL showed one public registration and no elevated membership.                                                                                                                                                                                             | PASS   |
| Login and generic failure feedback                         | Valid Login returned 302 and protected GET returned 200. Wrong-password and unknown-email POSTs both returned 200 with “Invalid login attempt.”                                                                                                                                                                                                                                    | PASS   |
| Logout and antiforgery                                     | Tokenless POST returned 400 and preserved the session. Valid POST returned 302 to Events; the next protected GET redirected to Login.                                                                                                                                                                                                                                              | PASS   |
| Legacy Administrator email conflict                        | A different user ID with the configured address and an empty normalized email caused Development startup to abort before role provisioning. SQL showed zero roles and memberships. The conflict row was removed.                                                                                                                                                                   | PASS   |
| Required inputs, confirmation mismatch and password policy | Each Register POST returned 200 with validation feedback. SQL showed only the successful public registration.                                                                                                                                                                                                                                                                      | PASS   |
| Session and role navigation                                | Anonymous navigation exposed Register and Login. Authenticated sessions showed Participant and Logout; elevated labels matched membership. All three accounts saw their own identity and the protected-page message.                                                                                                                                                               | PASS   |
| Form accessibility and responsive layout                   | Register and Login labels were associated with their inputs. Tab reached the inputs and submit buttons with visible focus. At 1280 and 375 CSS px, forms had no horizontal overflow and the Logout button remained visible for both elevated accounts.                                                                                                                             | PASS   |
| Retained public catalog and Details                        | Signed-out and signed-in Events GET returned the same two eligible Events in order. Library plus Academic returned one match; Movie plus Social returned the empty state. Unsupported size 11 returned 400. Malformed, zero, negative, and above-range pages normalized. Published Details returned 200; Draft and missing IDs returned 404.                                       | PASS   |
| Retained pagination                                        | With 52 practice Events and 54 public matches, sizes 10, 25, and 50 rendered 6, 3, and 2 pages. First, Previous, Next, and Last retained text, Category, and size. Filtered bounds and result ranges were correct. Apply filters reset to page 1 and Clear retained size. All four links were keyboard-focusable, and the pager wrapped at 320 CSS px without horizontal overflow. | PASS   |
| Temporary data cleanup                                     | The guarded cleanup removed 52 practice rows and left five Events in the verification copy. Both disposable Lesson 04 databases were removed. Before the approved original-database upgrade, a read-only check confirmed five Events owned by `seed-organizer-001` and only the original migration.                                                                                | PASS   |

### Migration Verification — Approved Upgrade of the Original Development Database

| Check                      | Observed result                                                                                                                                                                                                                                                                                                                                                                                                                                   |
| -------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Target and backup          | SQL Server LocalDB reported `DB_NAME() = CampusEventsDb`. A copy-only backup with checksums was taken before the upgrade and passed `RESTORE VERIFYONLY WITH CHECKSUM`. The backup and pre-upgrade snapshots were saved outside the repository.                                                                                                                                                                                                   |
| Baseline                   | User `seed-organizer-001` (Campus Events Office) owned Events 1–5. Their Category IDs were 1, 3, 2, 2, and 3, respectively. Categories were 1 Academic, 2 Social, and 3 Career. EF history contained only `20261204173508_InitialCemsCatalog`.                                                                                                                                                                                                    |
| EF Core upgrade            | The professor's database-update command ran with the pinned `dotnet-ef` 10.0.13 tool and a process-scoped Development connection targeting `CampusEventsDb`. History then contained `20261204173508_InitialCemsCatalog` and `20261204204059_AddIdentityAuthentication`.                                                                                                                                                                           |
| Data and constraints       | The pre/post-upgrade user, Event, and Category snapshots matched. All five Organizer and Category references also matched after Development provisioning. `CK_Events_CapacityPositive` and `CK_Events_StartBeforeEnd` retained their definitions and were enabled and trusted. Both Event foreign keys remained enabled and trusted with `NO_ACTION`.                                                                                             |
| Development provisioning   | Startup used the configured user secrets. `seed-organizer-001` received Organizer and `seed-administrator-001` received Administrator. Both had normalized Identity fields, a password hash, and a security stamp. SQL showed one verification Participant with zero elevated memberships.                                                                                                                                                        |
| HTTPS account verification | Registration redirected 302 to Events with confirmation and left the visitor signed out. Login redirected 302 to the local Participant page, which returned 200 and displayed the authenticated identity. Missing-token logout returned 400 and preserved the session. Valid logout redirected 302 to Events, and the next Participant request redirected 302 to Login. Both elevated accounts also logged in and reached Participant over HTTPS. |
| Retained catalog           | Events returned the same two eligible Events when signed out and signed in. Draft, Cancelled, and past Events were excluded. Published Details returned 200 and Draft Details returned 404.                                                                                                                                                                                                                                                       |
| Final build and tests      | `dotnet build` passed in 1.44 seconds with 0 warnings and 0 errors. `dotnet test` passed all 25 cases in 82 seconds with 0 failures and 0 skipped. The post-suite LocalDB query found zero fixture-owned databases, and the original catalog still had all five Events.                                                                                                                                                                           |

---

## Lesson 05 — Organizer Event Forms, Validation, and Ownership

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference                         | Implementation / Artifact                                     | Verification / Evidence                                                                                                                                                                                                  | Status                    | Notes                                                                                                                                                          |
| ----------------------------------------------- | ------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `UC-005`, `FR-EVT-001–003`                      | `EventsController.Create`, `EventInputModel`, `Create.cshtml` | Create POST redirected to Manage. SQL confirmed one new Draft with server-assigned metadata; refresh left one matching row.                                                                                              | PARTIAL                   | Draft creation verified for this slice. Wider UC-005 management behavior remains tracked.                                                                      |
| `FR-EVT-005`, `BR-AUT-002`                      | `Manage`, `Manage.cshtml`                                     | Anonymous GET challenged; Participant received AccessDenied and final 403; Organizer received 200. List included only the signed-in Organizer's five inherited Events across Draft, Published and Cancelled statuses.    | VERIFIED FOR LESSON SLICE | An alternate Organizer was provisioned through Identity in the disposable database, and that Organizer's Draft was absent from Manage.                         |
| `FR-EVT-004`, `BR-EVT-001`, `BR-EVT-003–004`    | `EventInputModel`, Category lookup, Create/Edit POST          | Missing input, whitespace Title, reversed and equal chronology, zero capacity, and absent Category 9999 reached the server. Each invalid form POST returned 200 with validation feedback and no persisted changes.       | PARTIAL                   | Validation of Draft Create and Edit verified. Later lifecycle and broader requirement coverage remain tracked.                                                 |
| `FR-EVT-006`, `BR-AUT-004`                      | Edit GET/POST with ownership and Draft predicates             | Owned Draft Edit passed. Invalid edits and missing, foreign, Published and Cancelled targets left SQL rows unchanged.                                                                                                    | PARTIAL                   | Wider FR-EVT-006 lifecycle scope remains tracked.                                                                                                              |
| `NFR-SEC-003`, `NFR-REL-001–002`                | Antiforgery, guarded assignments and save                     | Tokenless Create and Logout POST returned 400. Forged protected fields did not override owner, status or creation time. Whole-row snapshots were identical after rejected requests.                                      | VERIFIED FOR LESSON SLICE | Cross-feature security and reliability remain continuing obligations.                                                                                          |
| `NFR-USA-002`, `NFR-ACC-001–003`, `NFR-COM-002` | Organizer Razor views and stylesheet                          | Edge confirmed seven visible associated labels per form, field errors and a validation summary, preserved input, keyboard-reachable actions, and no horizontal overflow at 375 and 1280 CSS px. Shared CSS returned 200. | VERIFIED FOR LESSON SLICE | App outlines appeared when focus entered each date/time control. Edge's additional native subfield stop did not show the app-level outline on the outer input. |
| `FR-SRH-009`, `FR-ACC-001–007`, `AC-010`        | Inherited catalog, Identity and cumulative test suite         | HTTPS catalog and authentication regressions passed; all 36 automated cases passed.                                                                                                                                      | PARTIAL                   | Retained catalog and account behavior verified. Final-system acceptance remains open.                                                                          |

### Evidence Context

- Execution date: 2026-12-04. Branch: `lesson-05`. Commit: `6d380aa` — Lesson 05: Implemented and Verified. Previous baseline: `093e8ee`.
- Environment: Windows, net10.0, ASP.NET Core Development, Edge over local HTTPS, and SQL Server LocalDB. Organizer and Participant sessions were exercised separately; no classroom credential or authentication cookie was recorded.
- The original database had six Events before verification, including a pre-existing Workshop Draft at ID 6. Its duplicate was excluded only from the disposable copy. The disposable starting state for Create consisted of five inherited seed-owned Events and an independently owned Draft at ID 7.
- The original catalog retained IDs 1–6, all owned by `seed-organizer-001`, with unchanged Category references, title, status, schedule, and capacity. All mutations were confined to the verification database.

### Automated Verification

| Environment          | Build                | Test results                                                                                                              |
| -------------------- | -------------------- | ------------------------------------------------------------------------------------------------------------------------- |
| Lesson 05 checkpoint | 0 warnings, 0 errors | `dotnet test --no-build --logger "console;verbosity=normal"`: 36 executed, 36 passed, 0 failed, 0 skipped; about 123.6 s. |

### Manual Verification Evidence

| Scenario                                | Observed result                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  | Outcome |
| --------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------- |
| Create validation                       | Disabled native submission blocking for the test forms. Browser network evidence showed real POSTs for missing Description, whitespace Title, End before Start, End equal to Start, Capacity 0, and Category 9999. SQL confirmed Category 9999 was absent. Each returned 200 with field feedback, a summary and retained valid values. All six baseline rows stayed unchanged.                                                                                                                                                                                                                   | PASS    |
| Create and refresh                      | Valid POST redirected 302 to Manage. Refresh returned 200; one Workshop and seven total rows were observed.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | PASS    |
| Create antiforgery and protected fields | Tokenless POST returned 400 with no write. The valid POST carried forged `OrganizerId`, `Status`, and `CreatedAt`; SQL showed the server-assigned values below.                                                                                                                                                                                                                                                                                                                                                                                                                                  | PASS    |
| Owned Draft Edit GET                    | Returned 200 with all seven editable values.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | PASS    |
| Invalid owned Edit POST                 | Changed Title with invalid chronology returned 200, showed the error and retained attempted values. SQL was unchanged.                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | PASS    |
| Valid owned Edit POST                   | Redirected 302 to Manage. SQL showed the permitted changes below.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | PASS    |
| Edit rejection and ownership            | Changed-target GET and authentic-token POST returned 404 for the foreign Draft (ID 7), owned Published Event (ID 1), owned Cancelled Event (ID 4), and missing ID 999999. Complete Event snapshots stayed identical.                                                                                                                                                                                                                                                                                                                                                                             | PASS    |
| Role and authentication regression      | Anonymous Register returned 200; ordinary registration and valid login redirected. Incorrect credentials returned the generic error. Anonymous direct Manage/Create/Edit requests redirected 302 to Login. Participant requests redirected 302 to AccessDenied, then 403. Organizer navigation and the Organizer label appeared in the Organizer session. Participant GET returned 200 for the authenticated ordinary account. Logout GET returned 404, tokenless POST returned 400 and preserved the session, and valid POST redirected to Events followed by a Login challenge on Participant. | PASS    |
| Browser and CSS                         | Manage, Create and Edit loaded over HTTPS. At 1280 and 375 CSS px, measured document widths were 1265 and 360 px. Manage showed readable definition-list metadata. Tab reached Create, Edit, each field, Save and Cancel, and Shift+Tab moved back with visible focus. Both forms had seven associated visible labels. Shared `site.css` returned 200 as `text/css`.                                                                                                                                                                                                                             | PASS    |
| Public catalog                          | Baseline catalog showed only Library Research Night and Career Networking Lunch. The created Draft and missing Details returned 404; Published Details returned 200. Title and location searches, Category-only and combined filters, retained criteria, and the empty-result message passed.                                                                                                                                                                                                                                                                                                    | PASS    |
| Pagination regression                   | The guarded private dataset produced 54 public matches. All IDs across pages matched SQL ordering by StartDateTime and ID, including ties. Default size 10 and explicit 10, 25, 50 passed. First/Previous/Next/Last retained search, Category and size. Page 0, -3 and abc normalized to page 1; filtered 999 clamped to the last page. Sizes 11 and abc returned 400. Apply filters reset to page 1 and Clear retained page size 25 only.                                                                                                                                                       | PASS    |
| Cleanup                                 | The professor's guarded cleanup removed all 52 practice rows. The verification database was removed after checking its seven remaining rows and synthetic ownership. LocalDB showed zero Lesson 05 disposable databases and zero fixture-owned databases. Temporary startup code and process-scoped configuration were removed.                                                                                                                                                                                                                                                                  | PASS    |

### Database Verification

| Check                     | Observed SQL result                                                                                                                                                           |
| ------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Valid Create              | ID 8, Lesson 05 Verification Workshop, Draft, owner `seed-organizer-001`, Academic (ID 1), Engineering Hall, supplied description, January 15, 2027 10:00–12:00, capacity 40. |
| Server-assigned timestamp | `CreatedAt` was 2026-12-04 18:08:20.5270416 local, within the SQL clock readings bracketing the POST.                                                                         |
| Valid Edit                | Title became Lesson 05 Updated Workshop and capacity became 60. ID, owner, Draft status, CreatedAt and all other fields remained identical.                                   |
| Rejected Create/Edit      | Baseline snapshots matched after rejected requests, including the foreign Draft, Published and Cancelled targets.                                                             |

---

## Lesson 06 — Event Lifecycle, Business Rules, and Protected Mutations

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference                                    | Implementation / Artifact                                                              | Verification / Evidence                                                                                                                                                                                                                                 | Status                    | Notes                                                                                                                             |
| ---------------------------------------------------------- | -------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | --------------------------------------------------------------------------------------------------------------------------------- |
| `UC-005`, `FR-EVT-007`, `BR-EVT-002`                       | `EventsController.Publish`, Manage POST form, injected clock                           | Future Draft publication succeeded. Repeated, past-start, exact-start and foreign-owner requests were refused. SQL snapshots confirmed unchanged rows after rejected requests.                                                                          | VERIFIED FOR LESSON SLICE | Exact-start eligibility verified through fixed-clock automated tests.                                                             |
| `FR-EVT-008`, `BR-EVT-005`, `FR-SRH-001–002`, `FR-SRH-009` | Inherited Index `search/categoryId/page/pageSize` query                                | Filtered catalog displayed 26 eligible Events across two pages at size 25. Next and Previous retained all criteria. Displayed IDs matched SQL ordering. Sizes 10, 25 and 50 passed.                                                                     | VERIFIED FOR LESSON SLICE | Publication and cancellation correctly affected public discovery while preserving pagination behavior and deterministic ordering. |
| `FR-EVT-009`, `BR-EVT-006`                                 | `EventsController.Cancel`, Manage POST form                                            | Valid cancellation persisted Cancelled status. Draft, Cancelled, already-started, exact-start and foreign-owner requests were refused. SQL snapshots confirmed unchanged rows after refusals.                                                           | VERIFIED FOR LESSON SLICE | Successful cancellation preserved the Event ID and all fields other than Status.                                                  |
| `FR-EVT-010`, `FR-SRH-008`, `BR-EVT-007`                   | Persisted Cancelled state; Details accepts Published/Cancelled only                    | Cancelled Details returned HTTP 200 with visible cancellation notice. Public catalog excluded the Cancelled Event. Republish and Cancelled Edit requests were refused. Draft and missing Details returned 404.                                          | VERIFIED FOR LESSON SLICE | Cancelled is terminal; the persisted Event remains accessible through its known Details URL.                                      |
| `FR-EVT-011`, `BR-EVT-008`                                 | Delete confirmation GET; guarded `DeleteConfirmed` POST                                | Confirmation GET and Keep Event preserved the Draft. Valid POST removed the selected Draft. Published, Cancelled and foreign-owned deletion requests were refused. Automated and manual foreign-owner deletion checks passed.                           | PARTIAL                   | Requires a current-Registration count check.                                                                                      |
| `FR-EVT-004`, `FR-EVT-006`, `BR-EVT-009–010`               | Draft/Published Edit GET/POST; original input/Category validation; Cancelled rejection | Valid Published updates persisted permitted fields. Forged Status and OrganizerId values were ignored. Invalid Category and Cancelled Edit requests left persisted rows unchanged. Inherited Draft Edit regression passed.                              | PARTIAL                   | Requires an authoritative current-Registration count and capacity floor.                                                          |
| `FR-EVT-005`, `FR-ACC-006`, `BR-AUT-001–002`, `BR-AUT-004` | Owned Manage and per-action role/ownership checks                                      | Separate Organizer sessions verified foreign-owner Publish, Cancel, Delete and Edit refusals. SQL verification confirmed that unauthorized requests preserved the targeted Events.                                                                      | PARTIAL                   | This implementation secures the Organizer endpoints; the SRS also covers Participant and Administrator endpoints.                 |
| `NFR-SEC-001`, `NFR-SEC-003`                               | Role and owner guards; POST antiforgery                                                | Anonymous lifecycle POSTs redirected to Login. Non-Organizer requests redirected to AccessDenied and returned 403. Missing-token Organizer POSTs returned 400. Foreign-owner requests returned 404. SQL verification confirmed no unauthorized changes. | VERIFIED FOR LESSON SLICE | Server-side checks remained effective independently of visible action controls.                                                   |
| `NFR-USA-003–004`, `NFR-ACC-001–003`                       | Confirmation View; error/status messages; semantic controls and CSS                    | Deletion confirmation displayed an irreversible-action warning and named actions. Success and refusal feedback appeared after redirects. Keyboard focus and action activation were verified.                                                            | VERIFIED FOR LESSON SLICE | Manage and Delete were usable at 375 and 1280 CSS px. Accessibility tree inspected; screen reader not run.                        |
| `NFR-REL-001–002`, `AC-003`, `AC-005`, `AC-009–010`        | Guarded mutations, persisted Event entity, cumulative test suite                       | All 56 automated cases passed. All 18 prescribed manual scenarios passed. SQL comparisons confirmed valid persistence and unchanged state after rejected mutations.                                                                                     | PARTIAL                   | Lifecycle checks address one authorization-sensitive workflow; the SRS also requires registration and capacity coverage.          |

### Evidence Context

- Verification date: 2026-12-04.
- Branch: `lesson-06`.
- Previous baseline: `adc29b2` — Align RTM evidence with Lessons 01-05 scope.
- Environment: Windows, ASP.NET Core MVC, net10.0, Development and Testing.
- Database: SQL Server Express LocalDB.
- Browser: Microsoft Edge over local HTTPS.
- Application-local time during detailed manual verification: 2026-12-04 19:42 UTC−04.
- Automated test clock: Fixed 2026-04-15 12:00:00 UTC−04.
- Build: PASS — 0 warnings, 0 errors.
- Initial implementation checkpoint: 34 passed, 0 failed.
- Automated regression: 56 executed, 56 passed, 0 failed, 0 skipped.
- Automated test duration: 199.9 seconds.
- Detailed manual verification: 18 passed, 0 failed.
- No database schema migration was required for this lesson.

### Automated Verification

| Test / Scenario                                           | Cases  | Result   |
| --------------------------------------------------------- | ------ | -------- |
| Inherited controller regression tests                     | 14     | PASS     |
| Inherited catalog HTTP tests                              | 3      | PASS     |
| Inherited authentication HTTP tests                       | 8      | PASS     |
| Retained and updated Organizer tests                      | 10     | PASS     |
| `Publish_OwnedFutureDraft_UpdatesStateAndPublicDiscovery` | 1      | PASS     |
| `Publish_RejectedStatesOrTimes_NeverWrite`                | 4      | PASS     |
| `Cancel_RefusesIneligibleStateOrStart`                    | 4      | PASS     |
| `Delete_ConfirmationGetIsSafe_AndPostDeletesDraft`        | 1      | PASS     |
| `Delete_RefusesPublishedCancelledAndForeign`              | 3      | PASS     |
| `Edit_Published_ValidAndInvalidChanges`                   | 1      | PASS     |
| `Edit_CancelledIsRefused`                                 | 1      | PASS     |
| `LifecyclePosts_RequireRoleAndAntiforgery`                | 4      | PASS     |
| `Lifecycle_ForeignOwnerCannotMutate`                      | 2      | PASS     |
| **Total**                                                 | **56** | **PASS** |

The inherited Published Edit rejection case was removed because Lesson 06 permits editing owned Published Events. The foreign-owner and Cancelled Edit cases were retained and updated to reflect the new response contracts.

The cumulative suite used isolated, migrated SQL Server databases and real HTTP requests with Identity authentication and antiforgery protection.

### Manual Verification Evidence

Event IDs in the following table refer to the disposable Lesson 06 verification database unless otherwise specified.

| Scenario                                      | Observed HTTP response and feedback                                                                                                                                                                                                                                                             | Database verification                                                                                                                                                                                                    | Result |
| --------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ------ |
| Publish a future Draft                        | POST `/Events/Publish/36` returned 302 to Manage, followed by 200 with publication success feedback.                                                                                                                                                                                            | ID 36 changed from Draft to Published. All other fields matched.                                                                                                                                                         | PASS   |
| Published discovery and pagination            | Filtered GET, Next and Previous returned 200. Academic search at page size 25 displayed 1–25 and 26–26 of 26, retaining all criteria.                                                                                                                                                           | All 26 displayed IDs matched SQL ordering by StartDateTime and ID. Rows remained unchanged.                                                                                                                              | PASS   |
| Refuse nonfuture publication                  | Valid-token Publish POST for ID 6 returned 302 followed by 200 with the future-start requirement message.                                                                                                                                                                                       | Past Draft remained unchanged.                                                                                                                                                                                           | PASS   |
| Refuse repeated Publish                       | Valid-token Publish POST for ID 36 returned 302 followed by 200 with the Draft-only publication message.                                                                                                                                                                                        | Published row remained unchanged.                                                                                                                                                                                        | PASS   |
| Cancel a future Published Event               | Cancel POST for ID 36 returned 302 followed by 200 with cancellation success feedback.                                                                                                                                                                                                          | Status changed from Published to Cancelled. ID, owner and all other fields were preserved.                                                                                                                               | PASS   |
| Check Cancelled direct Details                | Anonymous GET `/Events/Details/36` returned 200 with the cancellation notice. Filtered catalog returned 200 and decreased from 26 to 25 matches.                                                                                                                                                | ID 36 remained Cancelled and was excluded from public catalog results.                                                                                                                                                   | PASS   |
| Refuse invalid cancellation                   | Valid-token Cancel POSTs for Draft 8, Cancelled 36 and already-started Published 9 returned 302 followed by 200 with applicable refusal messages.                                                                                                                                               | All three rows remained unchanged.                                                                                                                                                                                       | PASS   |
| Safe deletion confirmation                    | GET `/Events/Delete/7` returned 200 with title, Draft status and permanent-deletion warning. Keep Event returned to Manage. GET `/Events/DeleteConfirmed/7` returned 404.                                                                                                                       | Draft 7 remained unchanged after each request.                                                                                                                                                                           | PASS   |
| Confirm Draft deletion                        | POST `/Events/DeleteConfirmed/7` returned 302 followed by 200 with permanent-deletion feedback.                                                                                                                                                                                                 | ID 7 was absent. All unrelated rows matched their prior snapshots.                                                                                                                                                       | PASS   |
| Reject wrong-state deletion                   | Delete GETs for Published 11 and Cancelled 36 returned 404. Valid-token deletion POSTs returned 302 followed by 200 with the Draft-only refusal message.                                                                                                                                        | Both rows remained unchanged.                                                                                                                                                                                            | PASS   |
| Published Edit                                | Normal and forged-field Edit POSTs for ID 10 returned 302 followed by 200 with update success feedback.                                                                                                                                                                                         | Title, location and capacity changed as submitted. ID, Published status, owner and CreatedAt were preserved.                                                                                                             | PASS   |
| Invalid Published Edit                        | Edit POST for ID 10 with nonexistent Category 9999 returned 200 with Category validation feedback, retained title and repopulated Category options.                                                                                                                                             | Published row remained unchanged.                                                                                                                                                                                        | PASS   |
| Reject Cancelled Edit and republish           | Edit GET/POST and Publish POST for ID 36 returned 302 followed by 200 with applicable refusal feedback.                                                                                                                                                                                         | Cancelled row remained unchanged.                                                                                                                                                                                        | PASS   |
| Enforce ownership                             | Separately authenticated Organizer B submitted valid-token Publish, Cancel and Edit requests targeting Organizer A's Events and received 404. A supplemental manual check in CampusEventsDb used an existing foreign-owned Draft, ID 10. Both Delete GET and DeleteConfirmed POST returned 404. | Original foreign Publish, Cancel and Edit targets matched their snapshots. SQL confirmed the supplemental Draft remained present with its original ID, title, Draft status, capacity of 30 and original Organizer owner. | PASS   |
| Enforce authentication and forgery protection | Anonymous lifecycle POSTs redirected to Login. Ordinary Participant POSTs redirected to AccessDenied and returned 403. Organizer POSTs without tokens returned 400.                                                                                                                             | Drafts 7 and 8 and Published Events 10 and 11 remained unchanged during these checks.                                                                                                                                    | PASS   |
| Retain authentication and Create              | Registration, valid Login, generic invalid-login feedback, protected Participant access and POST Logout behaved as expected. Invalid Create returned 200 with capacity feedback; valid Create redirected 302.                                                                                   | Invalid Create made no write. Valid Create added exactly one Draft, ID 36, owned by `seed-organizer-001`.                                                                                                                | PASS   |
| Retain catalog and Details boundaries         | Sizes 10, 25 and 50 returned 200. Invalid sizes 11 and abc returned 400. Draft 8 and missing ID 999999 returned 404.                                                                                                                                                                            | Displayed IDs matched SQL ordering and persisted rows remained unchanged.                                                                                                                                                | PASS   |
| Accessible interaction and responsive display | Manage and Delete returned 200 at 375 and 1280 CSS px without horizontal overflow. Tab reached action controls with visible focus. The accessibility tree exposed named Delete and Keep controls; Enter activated Keep Event.                                                                   | Drafts 7 and 8 remained unchanged during accessibility checks.                                                                                                                                                           | PASS   |

### Verification Notes

- The supplied automated deletion test expects HTTP 404 for GET `/Events/DeleteConfirmed/{id}`, while the guided walkthrough states HTTP 405. The actual observed response was 404, matching the supplied automated test. No deletion occurred through GET.
- Exact-start publication and cancellation refusals passed through the fixed-clock automated suite. Development browser checks used actual past and future times. A separate one-second boundary was not exercised.
- The initially incomplete manual foreign-owner deletion scenario was repeated against an existing Draft in the Development database. The second account held the Organizer role but did not own the Event. Both confirmation GET and deletion POST returned 404, and SQL confirmed the Draft remained present.
- Accessibility checks included keyboard navigation, visible focus, semantic action names, feedback and responsive layout. A screen reader was not run.

### Database Verification and Cleanup

The disposable Development database contained synthetic verification accounts and Events. Before-and-after SQL comparisons confirmed that successful lifecycle commands affected only the intended Event and permitted fields, while rejected requests preserved existing rows.

The disposable database, synthetic data and temporary verification files were removed. Post-verification LocalDB inspection showed zero Lesson 06 verification databases and zero fixture-owned databases.

A supplemental manual ownership check used a temporary Organizer account and Draft Event in the original CampusEventsDb. The authorized owner removed the temporary Draft after the foreign-owner checks passed.

The temporary Organizer account was subsequently removed. The initial SQLCMD account deletion encountered a QUOTED_IDENTIFIER session configuration error. Enabling QUOTED_IDENTIFIER allowed the cleanup to complete successfully without application code changes.

Final SQL inspection confirmed that the temporary Draft and Organizer account were absent and that the original seven Events remained.

Git diff check: PASS.

The current-Registration count condition for Draft deletion and the current-Registration capacity floor for Published Edit remain PARTIAL, as prescribed by Lesson 06.
