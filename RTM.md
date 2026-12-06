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

---

## Lesson 07 — Participant Registration, Capacity, and Reliability

### SRS Traceability Matrix Update with Evidence

| Requirement / Reference                                        | Implementation / Artifact                                                                      | Verification / Evidence                                                                                         | Status                    | Notes                                                         |
| -------------------------------------------------------------- | ---------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- | ------------------------- | ------------------------------------------------------------- |
| `UC-003`; `FR-REG-001`–`FR-REG-005`; `BR-REG-001`–`BR-REG-004` | `Registration`, `RegistrationService`, protected Register POST, SQL Server indexes/transaction | SQL uniqueness, 3 relational cases, protected HTTP cases, manual 1–5 and 14, and observed SQL lock wait passed. | VERIFIED FOR LESSON SLICE | Final seat persisted once.                                    |
| `UC-004`; `FR-REG-006`–`FR-REG-008`; `BR-REG-005`–`BR-REG-006` | Mine, owner-scoped Cancel, derived counts                                                      | Mine scope, foreign and own cancellation, started and future Cancelled cases passed in manual 6–10.             | VERIFIED FOR LESSON SLICE | Fixed-clock HTTP confirmed equality refusal.                  |
| `FR-SRH-004`; `FR-SRH-008`                                     | Details view model and persisted counts; retained Cancelled visibility                         | Direct Details case and HTTPS Details checks passed. Counts updated after Register and Cancel.                  | VERIFIED FOR LESSON SLICE | Published/Cancelled returned 200. Draft/missing returned 404. |
| `FR-EVT-011`; `BR-EVT-008`                                     | Transactional Draft Delete POST and Registration existence check                               | HTTP regression and manual 11 preserved the Draft and its current row.                                          | VERIFIED FOR LESSON SLICE | An unregistered Draft still deleted.                          |
| `FR-EVT-004`; `FR-EVT-006`; `BR-EVT-009`                       | Owned Edit transaction and current Registration count floor                                    | Capacity-floor, ordered and competing HTTP cases plus manual 12–15 passed.                                      | VERIFIED FOR LESSON SLICE | Owner/status retention and coordinated count checks observed. |
| `NFR-REL-001`–`NFR-REL-003`; `AC-005`; `AC-009`                | SQL Server persistence, constraints, coordinated writers, controlled rejections                | Migration and direct SQL constraint probes passed. Rejected and racing writes preserved the invariant.          | PARTIAL                   | Evidence covers Registration and current Organizer workflows. |
| `AC-004`                                                       | Participant Register, Mine, Cancel                                                             | Registration, Mine and cancellation produced the expected HTTPS and SQL outcomes.                               | VERIFIED FOR LESSON SLICE | Edge keyboard workflow also passed.                           |
| `AC-010`                                                       | Existing cumulative test suite plus added registration tests                                   | 69 discovered/executed/passed, 0 failed, 0 skipped. All 56 inherited cases retained.                            | PARTIAL                   | Broader final-system test coverage remains open.              |
| `FR-ACC-006`                                                   | Participant/Organizer authorization retained                                                   | Anonymous requests challenged, tokenless POST returned 400 and foreign cancellation returned 404.               | PARTIAL                   | Administrator scope remains open.                             |

### Evidence Context

- Executed 2026-12-04, America/La_Paz (UTC−04). Branch `lesson-07`, accepted HEAD `53861b9`. Lesson 07 is unstaged.
- Windows, .NET SDK 10.0.400, EF Core/Identity 10.0.13 and SQL Server LocalDB. Edge 158.0.4370.45 over HTTPS for keyboard/UI interaction. Direct HTTPS requests used independent authenticated sessions and real antiforgery tokens. SQL evidence used fresh connections.
- Development fixture `CemsL07Manual_a83831b7ce0b4b8e9aa892bb74f7b337` used synthetic Participants A, B, C and the seeded Organizer. Manual observations ran about 20:29–20:32 local. Except the stated past and fixed-clock fixtures, Events were future-dated.

### Migration and Database Integrity

- EF migration `20261205002308_AddParticipantRegistrations` was inspected, including its designer and snapshot. It adds `Registrations(Id, UserId, EventId, CreatedAt)`, an identity primary key, `IX_Registrations_EventId` and unique `IX_Registrations_UserId_EventId` in that order. Both trusted FKs use `NO_ACTION` in SQL Server. Rollback targets the new table.
- A copy-only checksum backup of `CampusEventsDb` passed `RESTORE VERIFYONLY WITH CHECKSUM` outside the repository. The populated rehearsal and the original migration completed using pinned `dotnet-ef` 10.0.13 in Release. Before/after snapshots matched for the seven Events, Categories, account identifiers/display names, role memberships and Event constraints.
- Direct disposable SQL probes rejected a duplicate pair (2601), a missing Event FK (547), and deletion of a registered Event (547). The row count stayed unchanged after the probes.

### Initial Application Checkpoint

| Group                        | Observed checks                                                                                                                                                                                                                                                                                                            | Result |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------ |
| Application and database (5) | Build, HTTPS startup, applied migration, SQL constraints, inherited Event and Identity access.                                                                                                                                                                                                                             | PASS   |
| Event Details (8)            | Capacity/count, anonymous Login link, eligible Register, confirmation and new counts, already-registered state, full state, Cancelled Details without Register, Draft/missing 404.                                                                                                                                         | PASS   |
| My Registrations (8)         | Navigation, current rows, foreign rows absent, own Cancel, released capacity, foreign refusal, started refusal, future Cancelled cancellation.                                                                                                                                                                             | PASS   |
| Organizer (7)                | Create, Publish/Cancel, unregistered Draft deletion, registered Draft refusal, Capacity floor, valid Capacity change, and retained ownership and protected-field safeguards. Edge also verified foreign Edit GET and POST 404 and a valid owned Edit with forged owner/status. SQL showed only Title and Capacity changed. | PASS   |
| Regression and interface (8) | Search/Category, sizes 10/25/50, invalid size 400, navigation/Login/POST Logout, named controls, visible focus, 375/1280 px layout, and status/alert feedback.                                                                                                                                                             | PASS   |

Checkpoint total: 36 PASS, 0 FAIL, 0 NOT EXECUTED. The Organizer follow-up ran in a separate disposable Development catalog at approximately 20:37 local. The owned Published ID 6 retained its owner, status and CreatedAt when Capacity increased 40 → 41. The foreign Draft ID 7 existed before both 404 probes and its full row stayed unchanged.

### Automated Verification

`dotnet --info` and `dotnet restore .\CampusEvents.slnx` ran. The default Debug output was locked by an existing app process. Release `dotnet build .\CampusEvents.slnx --no-restore -c Release` passed with 0 warnings and 0 errors. The test project ran with `-c Release --no-build --no-restore --list-tests` and then `--logger "console;verbosity=normal"`.

| Inventory            | Result                                                                                                                      |
| -------------------- | --------------------------------------------------------------------------------------------------------------------------- |
| Retained and added   | 56 inherited cases retained. Added 3 service, 1 direct Details and 9 HTTP cases, including two ordered Register/Edit cases. |
| Discovery            | 42 methods, 69 cases. 39 parameterized cases across 12 methods.                                                             |
| Executed             | 69 passed, 0 failed, 0 skipped in 4.8497 minutes.                                                                           |
| Case totals by class | Authentication HTTP 8, Events controller 15, Events HTTP 3, Organizer HTTP 40, Registration service 3.                      |

Tests used isolated migrated LocalDB catalogs and the existing fixed UTC−04 clock. The separate exact-start HTTP verification set application-local time to 2026-04-15 12:00 UTC−04.

### Manual Verification Evidence

Event fixture starts were at 20:29 local: IDs 8–11 on Dec. 6–9, ID 12 on Dec. 3, and IDs 13–16 on Dec. 10–13. Status is Published unless Draft or Cancelled is specified. Registration numbers refer to persisted rows in the disposable catalog.

| Scenario                             | Actor, actual HTTP response and feedback                                                                                                                                                                                       | Before → after SQL evidence                                                       | Result |
| ------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------- | ------ |
| 1. Valid enrollment and availability | A, Register 8 POST → 302 Details, then 200 with confirmation and already-registered state.                                                                                                                                     | Capacity 2, 0 → 1 (row 1). Remaining 1.                                           | PASS   |
| 2. Duplicate enrollment              | A, Register 8 POST → 302 Details, duplicate alert.                                                                                                                                                                             | Row 1 retained, count 1 → 1. Unique pair verified.                                | PASS   |
| 3. Full Event                        | B registered successfully. C’s Register 8 POST → 302 Details, Full alert.                                                                                                                                                      | Capacity 2, rows 1 → 1 and 2, then unchanged at count 2.                          | PASS   |
| 4. Ineligible Event                  | A, Register POSTs for Draft 10, Cancelled 11 and started 12 → 302 Events, unavailable alert. Draft Details 404. Fixed-clock Register 19 at exact start also returned 302 Events with the alert.                                | Capacity 2 and count 0 → 0 for each probe.                                        | PASS   |
| 5. Anonymous or tokenless POST       | Register 9 POST returned 302 Login for anonymous, 400 for signed-in A without a token.                                                                                                                                         | Capacity 2 and count 0 → 0.                                                       | PASS   |
| 6. Mine scope                        | A and B each got Mine 200 with only their own rows. A’s separate Event 13 was absent from B’s page.                                                                                                                            | ID 8 rows 1 (A), 2 (B) remained. ID 13 row 3 belonged to A.                       | PASS   |
| 7. Own cancellation before start     | A, Cancel row 1 POST → 302 Mine, success. Details 8 current count decreased.                                                                                                                                                   | ID 8 rows 1 and 2 → row 2. Capacity stayed 2.                                     | PASS   |
| 8. Foreign cancellation              | A, Cancel the existing B row 2 POST → 404.                                                                                                                                                                                     | ID 8 rows 1 and 2 both present before and after the probe.                        | PASS   |
| 9. Started cancellation              | A, Cancel row 4 for Event 12 POST → 302 Mine, before-start refusal. Fixed-clock Cancel row 12 for Event 19 returned the same outcome at exact start.                                                                           | Both targets retained their owned row and Capacity 2.                             | PASS   |
| 10. Cancelled Event before start     | A, Cancel row 5 for Cancelled Event 11 POST → 302 Mine, success.                                                                                                                                                               | Capacity 2, row 5 → no rows. Event stayed Cancelled.                              | PASS   |
| 11. Draft deletion guard             | Organizer, DeleteConfirmed 10 POST → 302 Manage, current-registration refusal.                                                                                                                                                 | Draft 10 and its anomalous row 6 remained.                                        | PASS   |
| 12. Published Capacity floor         | Organizer, Edit 8 POST with Capacity 1 → 200 Edit. Field error showed count 2 and retained attempted 1.                                                                                                                        | Capacity 2 and rows 2 and 7 unchanged.                                            | PASS   |
| 13. Valid Capacity update            | Organizer, Edit 8 POST with Capacity 3 → 302 Manage, updated feedback.                                                                                                                                                         | Capacity 2 → 3, rows 2 and 7 unchanged. All other Event fields matched.           | PASS   |
| 14. Competing final seat             | A and B concurrently POST Register 14. Both redirected 302 Details. A confirmed, B received Full.                                                                                                                              | Capacity 1, zero rows → one, row 8 owned by A.                                    | PASS   |
| 15. Register versus Edit             | B’s Register 15 returned 302 Details and confirmation. Organizer’s concurrent Edit to Capacity 1 returned 200 and the floor error.                                                                                             | Capacity stayed 2. A’s row 9 joined by B’s row 10, count 1 → 2.                   | PASS   |
| 16. Public and lifecycle regressions | Filtered catalog GETs at 10/25/50 returned 200, invalid size returned 400, and Cancelled Details returned 200. Organizer Create/Publish/Cancel/Delete and Logout POSTs redirected, and subsequent protected access challenged. | Event 17 moved Draft → Published → Cancelled. Empty Draft 18 was removed.         | PASS   |
| 17. Accessible and keyboard UI       | Edge Tab plus Enter/Space activated Login link, Register, My Registrations and Cancel. Details/Mine fit at 375 and 1280 px and showed named native POST controls and visible status feedback.                                  | Event 9 Capacity 2; keyboard-created row 13 was removed by keyboard cancellation. | PASS   |

### SQL Server Lock Coordination

In the disposable Development database, future Published Event 16 had Capacity 2 and zero rows. Session A (SPID **55**) held `UPDLOCK, HOLDLOCK` in one transaction. Session B (SPID **54**) submitted C’s authenticated Register POST and was still pending when SQL Server reported `LCK_M_U`, blocked by 55, with 248 ms recorded wait. Session A committed in the original connection. Session B returned HTTP 302 to Details and displayed confirmation. Fresh SQL showed Capacity 2 with one committed row, ID 11 for C. **PASS.**

### Verification Notes

All 17 manual scenarios passed. Earlier Edge harness timing/activation attempts were superseded by a successful keyboard run. The professor’s model filename is `Event.cs`; the inherited Event type resides in `Models/Events.cs`. The Lesson 06 unknown-status Edit guard was preserved with rollback. The automated examples were added to the existing suite, and the exact-start host was disposable verification code.

The concurrent Registration cancellation versus Organizer Edit of the Event start time is not yet proven safe. Lesson 07 does not coordinate the cancellation decision with the Event-row locking protocol used by Edit. This remaining concurrency scenario is explicitly deferred to Lesson 09. Successful final-seat and Register-versus-Capacity-Edit verification does not establish safety for this separate scenario.

### Database Verification and Cleanup

The final original snapshot matched the pre-upgrade records, with seven inherited Events, zero verification Events and zero Registrations. The rehearsal/verification database, the separate Organizer follow-up catalog, and their temporary harnesses and Edge profiles were removed after verification. SQL reported zero open verification write transactions, zero Lesson 07 databases and zero fixture-owned test databases. Lesson 08, staging, commit and push remain outside this checkpoint.

### Supplemental Verification — Participant Area Correction

**Date and time:** 2026-12-04 20:57:22 UTC−04 (browser verification). Branch `lesson-07`; baseline `5123303`.

**Correction:** The independent GitHub audit identified the missing Lesson 07 update to `src/CampusEvents/Views/Participant/Index.cshtml`. The professor's supplied view was restored and verified. The Lesson 09 cancellation-versus-start-time Edit limitation is documented in Verification Notes. Its implementation remains unchanged.

**Environment:** Windows Release, SQL Server LocalDB, and Edge 158.0.4370.45. The existing HTTPS launch profile ran with a process-local port override to 7288 because a default port was occupied. Browser mutations used a disposable Development database.

| Check                             | Observed result                                                                                                                                                                                               | Status |
| --------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------ |
| 1. Release build                  | `dotnet build .\CampusEvents.slnx --no-restore -c Release` succeeded in 8.73 seconds with 0 warnings and 0 errors.                                                                                            | PASS   |
| 2. Cumulative tests               | Release `dotnet test` with `--no-build --no-restore --logger "console;verbosity=normal"` passed all 69 cases, with 0 failed and 0 skipped. Runner duration was 4.7264 minutes.                                | PASS   |
| 3. Authenticated Participant Area | `GET /Participant` returned 200. The page displayed “You are authenticated and can use Participant registration features.” Browse Events and My Registrations were visible.                                   | PASS   |
| 4. Browse Events link             | Clicking Browse Events in Edge sent `GET /Events`, returned 200, and displayed Upcoming Campus Events with Event cards.                                                                                       | PASS   |
| 5. My Registrations link          | Clicking My Registrations in Edge sent `GET /Registrations/Mine`, returned 200, and showed the synthetic Participant's Library Research Night Registration. SQL confirmed one owned Registration for Event 1. | PASS   |
| 6. Anonymous protection           | Anonymous `GET /Participant` returned 302 to `/Account/Login?ReturnUrl=%2FParticipant`. The Login page returned 200 and displayed the sign-in form.                                                           | PASS   |

**Cleanup:** Stopped the supplemental HTTPS host and removed the disposable databases, synthetic data, Edge profiles, logs and temporary script. LocalDB reported zero supplemental and zero fixture-owned databases. The original `CampusEventsDb` snapshot matched before and after, including seven inherited Events and zero Registrations.

---

## Lesson 08 — Organizer Oversight and Administrator Workflows

**Lesson revision:** 2026.11.09.1

### Requirements Traceability

| Requirement / Reference                  | Implementation / Artifact                                                                                                              | Verification / Evidence                                                                                                                                        | Status                    | Notes                                                                                                                                                                 |
| ---------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `UC-006`, `FR-REG-009`, `FR-REG-010`     | `OrganizerRegistrationViewModel`, authorized `EventsController.Registrations` action, read-only Registration view and management links | Owned Event HTTP 200, foreign Event HTTP 404, dual-role HTTP 200, persisted participant and availability comparison                                            | VERIFIED FOR LESSON SLICE | Includes the explicit Organizer+Administrator cross-owner Registration read exception. Administrator-only accounts cannot access the Organizer Registration endpoint. |
| `FR-ADM-001`, `BR-AUT-003`, `BR-AUT-004` | Administrator-protected `AdminController`, `AdminUsersController` and `AdminCategoriesController`                                      | Authenticated HTTP role tests and manual anonymous/non-Administrator route requests                                                                            | VERIFIED FOR LESSON SLICE | Server-side authorization verified independently of navigation visibility.                                                                                            |
| `FR-ADM-002`, `UC-007`                   | Existing-user Organizer membership listing and Identity-backed grant/remove commands                                                   | Membership changes, fresh-session authorization, duplicate commands, unknown-user refusals and preserved Event ownership                                       | VERIFIED FOR LESSON SLICE | Only Organizer membership changes. Existing authentication cookies may retain previously issued claims until refreshed.                                               |
| `FR-ADM-003`, `UC-008`                   | `AdminEventsViewModel`, application-wide Event query, bounded pagination and Administrator Event oversight view                        | Empty and 1/10/11/57-Event datasets, all owners/statuses, 10/25/50 page sizes, stable ordering, invalid-size HTTP 400, normalized page boundaries              | VERIFIED FOR LESSON SLICE | Public and Organizer query scopes remain unchanged. Paging follows the Lesson 08 contract; CR-005 remains proposed.                                                   |
| `FR-ADM-004`, `FR-EVT-010`, `UC-008`     | Administrator-only cancellation POST using `TimeProvider`, persisted-state eligibility checks and retained navigation state            | Cross-owner Published cancellation, unchanged ownership and Registration rows, ineligible-state refusals, fixed-clock exact-start case, missing-token HTTP 400 | VERIFIED FOR LESSON SLICE | Cancellation preserves the Event record and owner. Concurrent Administrator cancellation versus Event Edit remains deferred to Lesson 09.                             |
| `FR-ADM-005`, `FR-ADM-006`, `BR-CAT-001` | Category input model, Create/Edit forms, collated duplicate pre-check, explicit column collation and unique index migration            | Valid Create/Edit, case-variant conflicts, retained attempted input, unchanged-name Edit, preserved Category ID and Event association, direct SQL error 2601   | VERIFIED FOR LESSON SLICE | Case-insensitive uniqueness enforced by `IX_Categories_Name`. Migration inspected and applied to the Development database.                                            |
| `FR-ADM-007`, `BR-CAT-002`               | Category confirmation model, read-only Delete GET, guarded DeleteConfirmed POST and restrictive Event→Category foreign key             | Referenced Category refusal, unchanged Event and Category records, successful unused Category deletion and direct SQL error 547                                | VERIFIED FOR LESSON SLICE | SQL Server foreign key remains the final relational integrity backstop.                                                                                               |
| `FR-ACC-006`, `AC-006`, `AC-007`         | Retained Participant and Organizer protection; new Administrator authorization and role-aware navigation                               | Authenticated HTTP role and ownership matrix, inherited regression tests and Edge navigation verification                                                      | PARTIAL                   | Lesson 08 verification passed. Broader project-wide acceptance remains open.                                                                                          |
| `AC-005`, `AC-009`, `AC-010`             | Database constraints, controlled business-rule refusals and cumulative relational/authenticated HTTP tests                             | 90 automated cases passed, database integrity verification, twelve prescribed manual scenarios and supplemental checks                                         | PARTIAL                   | Lesson 08 verification passed. Final project-wide acceptance and stabilization remain open.                                                                           |

### Verification Context

- Verification date: December 4, 2026.
- Branch: `lesson-08`.
- Accepted inherited baseline: `0f9ce0022ee819579505b4cb839ee67f85c9e3d9` — Lesson 07: Complete Participant Area and RTM Evidence.
- Environment: Windows, .NET SDK 10.0.400, EF Core 10.0.13, SQL Server LocalDB and Microsoft Edge 158.0.4370.45.
- Final build configuration: Release.
- Original Development database: `CampusEventsDb` on `(localdb)\MSSQLLocalDB`.
- Automated verification used the inherited isolated, migrated SQL Server fixture and authenticated MVC HTTP host.
- Browser verification used synthetic accounts and records in disposable Development databases over HTTPS.
- The inherited fixed-clock convention was retained for deterministic time-boundary verification.
- The original Development database was not mutated during Codex verification.

### Implementation Inspection and Corrections

The application implementation was inspected against the professor's complete Lesson 08 Design and Coding instructions. All 25 required application file paths were accounted for.

The following implementation corrections were completed before final verification:

- Moved the View Registrations link in `Views/Events/Manage.cshtml` ahead of the status-specific branches so it appears for owned Draft, Published and Cancelled Events.
- Corrected the locations of the four Category views to `Views/AdminCategories/`.
- Removed an unmatched closing brace from `Views/Shared/_Layout.cshtml`.

The corrected implementation retains the inherited Event lifecycle, owner-scoped Organizer mutations, Participant cancellation, Registration service, SQL Server registration coordination and guarded Capacity Edit behavior.

No optional exercises or Lesson 09 implementation changes were introduced.

### Category Migration Verification

Migration: `20261205014300_EnforceCategoryNameUniqueness`.

The migration was generated, inspected and applied manually before the independent verification session.

| Migration verification                 | Observed result                                                                            | Status |
| -------------------------------------- | ------------------------------------------------------------------------------------------ | ------ |
| Duplicate-name preflight               | Zero conflicting names after trimming and case-insensitive comparison                      | PASS   |
| Name-length preflight                  | Zero names exceeding 100 UTF-16 code units                                                 | PASS   |
| Generated migration                    | `Up()` changes Category Name and creates the unique index; `Down()` reverses these changes | PASS   |
| Model snapshot                         | Category name length, collation and unique index changes only                              | PASS   |
| Development database update            | Migration applied successfully using EF Core 10.0.13                                       | PASS   |
| Category Name type                     | Non-null `nvarchar(100)`; maximum length 200 bytes                                         | PASS   |
| Category Name collation                | `SQL_Latin1_General_CP1_CI_AS`                                                             | PASS   |
| Category unique index                  | Enabled `IX_Categories_Name`, keyed on Name                                                | PASS   |
| Event→Category relationship            | Enabled, trusted restrictive foreign key; SQL Server `NO_ACTION`                           | PASS   |
| Inherited Event constraints            | Both Event check constraints retained                                                      | PASS   |
| Registration relationships and indexes | Both foreign keys and Registration indexes retained                                        | PASS   |
| Identity schema                        | Retained                                                                                   | PASS   |
| Existing Event relationships           | All seven inherited Event IDs and Category associations preserved                          | PASS   |
| Post-migration build                   | Successful in 2.6 seconds                                                                  | PASS   |

During independent verification, the generated migration, Designer and model snapshot were inspected. All four migrations were applied to fresh disposable SQL Server databases. The two preflight queries were repeated against the already-migrated original database and returned zero conflicting rows.

Direct relational integrity probes used disposable verification data:

- A case-variant duplicate Category insert was rejected with SQL Server error **2601**, identifying `IX_Categories_Name`.
- Deletion of an Event-referenced Category was rejected with SQL Server error **547**, identifying `FK_Events_Categories_CategoryId`.

The referenced Category and Event records remained intact.

### Design and Coding Checkpoints

The following checkpoints were verified retrospectively against the completed Lesson 08 application. Intermediate implementation states are not represented as separately executed verification sessions.

| Checkpoint                                    | Observed evidence                                                                                                        | Status |
| --------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ | ------ |
| 1. Organizer Registration projection          | Persisted participant data, configured capacity, current count and remaining capacity agreed with SQL and public Details | PASS   |
| 2. Owned Event management links               | View Registrations available for owned Draft, Published and Cancelled Events                                             | PASS   |
| 3. Ordinary Organizer ownership boundary      | Foreign Event Registration request returned HTTP 404 without participant disclosure                                      | PASS   |
| 4. Dual-role exception                        | Organizer+Administrator could access a foreign Event Registration page and return to Administrator oversight             | PASS   |
| 5. Administrator oversight scope              | Mixed-owner and mixed-status Events displayed across bounded pages                                                       | PASS   |
| 6. Administrator pagination                   | 10/25/50 page sizes, stable ordering, correct ranges, normalized page input and invalid-size refusal                     | PASS   |
| 7. Administrator cancellation                 | Eligible cross-owner cancellation succeeded; ineligible requests were refused without unintended changes                 | PASS   |
| 8. Administrator role protection              | Anonymous and non-Administrator requests received the expected authorization outcomes                                    | PASS   |
| 9. Organizer membership commands              | Grant and removal succeeded for an existing account                                                                      | PASS   |
| 10. Fresh-session authorization               | Organizer access changed after reauthentication; Event ownership persisted                                               | PASS   |
| 11. Duplicate and unknown membership commands | Controlled duplicate-operation feedback and HTTP 404 for unknown IDs                                                     | PASS   |
| 12. Category migration and integrity          | Reviewed migration, applied schema and direct SQL uniqueness/FK probes passed                                            | PASS   |
| 13. Category list and Create                  | Empty list and valid Category creation verified                                                                          | PASS   |
| 14. Duplicate Category Create                 | Case-variant conflict returned the form with field error and attempted input                                             | PASS   |
| 15. Category Edit                             | Cross-record duplicate rejected; unchanged-name and valid rename accepted                                                | PASS   |
| 16. Category deletion                         | Confirmation GET was non-mutating; referenced deletion refused; unused deletion succeeded                                | PASS   |
| 17. Administrator dashboard                   | All three management destinations rendered successfully                                                                  | PASS   |
| 18. Role-aware navigation                     | Independent Organizer, Administrator and dual-role navigation behaved as prescribed                                      | PASS   |
| 19. Accessibility spot check                  | Edge keyboard navigation, visible focus, labels, feedback and narrow-viewport layout verified                            | PASS   |
| 20. Privacy notice                            | Updated notice matched the observed endpoint authorization behavior                                                      | PASS   |

**Checkpoint result:** 20/20 passed.

### Automated Verification

Commands:

```cmd
dotnet restore .\CampusEvents.slnx
dotnet build .\CampusEvents.slnx --no-restore -c Release
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --no-build --no-restore -c Release --list-tests
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj --no-build --no-restore -c Release --logger "console;verbosity=normal"
```

An interim Debug verification run preceded the Razor corrections. A remaining test host locked the Debug output during the subsequent rebuild. Release configuration was used consistently for final verification of the corrected implementation.

| Execution result          | Observed value |
| ------------------------- | -------------- |
| Restore                   | Successful     |
| Final Release build       | Successful     |
| Build duration            | 6.51 seconds   |
| Build warnings            | 0              |
| Build errors              | 0              |
| Inherited automated cases | 69             |
| New Lesson 08 cases       | 21             |
| Total discovered cases    | 90             |
| Total executed cases      | 90             |
| Passed                    | 90             |
| Failed                    | 0              |
| Skipped                   | 0              |
| Test execution duration   | 6.3227 minutes |

The required tests were added to the inherited `tests/CampusEvents.Tests/OrganizerEventHttpTests.cs` class using the established SQL Server fixture, fixed clock, Identity accounts and authenticated HTTP test infrastructure.

| New test method                                                       | Executed cases | Result   |
| --------------------------------------------------------------------- | -------------: | -------- |
| `OrganizerOversight_OwnerForeignAndDualRoleScopesAreEnforced`         |              1 | PASS     |
| `AdminRoutes_RequireAdministrator`                                    |              4 | PASS     |
| `AdminCancel_FuturePublishedOtherOwnersEvent_RetainsOrganizerId`      |              1 | PASS     |
| `AdminCancel_MissingAntiforgeryTokenIsRejected`                       |              1 | PASS     |
| `AdminCancel_RejectsInvalidStateAndTime`                              |              4 | PASS     |
| `OrganizerRole_GrantAndRemoveChangeMembershipOnly`                    |              1 | PASS     |
| `Categories_CaseVariantNamesConflict`                                 |              1 | PASS     |
| `CategoryDatabase_UniqueIndexRejectsCaseVariants`                     |              1 | PASS     |
| `CategoryDelete_ReferencedRefusedAndUnusedSucceeds`                   |              1 | PASS     |
| `RegistrationLinks_ReflectIndependentRolesAndOwnerScope`              |              1 | PASS     |
| `AdminEvents_EmptyAndFirstPageBoundaries_AreExplicit`                 |              4 | PASS     |
| `AdminEvents_PaginatesAcrossAllOwnersAndStatuses_WithStablePageState` |              1 | PASS     |
| **Total new cases**                                                   |         **21** | **PASS** |

The original automated inventory contributes fifteen cases. The updated Lesson 08 regression inventory additionally requires six navigation and pagination cases.

The supplied test code blocks matched the added source after whitespace normalization. Complete source implementations for the three supplemental test methods were unavailable in the supplied materials; those methods were implemented from the professor's expressly documented acceptance contracts using the inherited authenticated HTTP infrastructure.

All 69 inherited cases were retained.

| Test class               | Executed cases | Passed |
| ------------------------ | -------------: | -----: |
| AuthenticationHttpTests  |              8 |      8 |
| EventsControllerTests    |             15 |     15 |
| EventsHttpTests          |              3 |      3 |
| OrganizerEventHttpTests  |             61 |     61 |
| RegistrationServiceTests |              3 |      3 |
| **Total**                |         **90** | **90** |

### Manual Verification

Verification used independent authenticated sessions representing Organizer A, Organizer B, Administrator-only, ordinary Participant, Organizer+Administrator and anonymous access.

Event, Category and Registration IDs in the following evidence identify disposable verification records, not the original Development data.

| Scenario                          | Observed request and response                                                                                                                                                                                                                                                          | Persisted-state evidence                                                                                          | Result |
| --------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- | ------ |
| 1. Owned Registration view        | Organizer A, `GET /Events/Registrations/6` → 200. Two participant records displayed, Capacity 4, current count 2 and remaining capacity 2. Public Details displayed matching counts without participant identities.                                                                    | Registration rows 1 and 2 unchanged.                                                                              | PASS   |
| 2. Forged ownership               | Organizer A, `GET /Events/Registrations/7` → 404. No private participant information displayed.                                                                                                                                                                                        | Foreign Event Registration rows unchanged.                                                                        | PASS   |
| 3. Dual-role exception            | Organizer+Administrator accessed the foreign Registration page → 200 and could return to Administrator oversight. Ordinary Organizer access remained denied.                                                                                                                           | Read-only participant projection; no mutation.                                                                    | PASS   |
| 4. Protected Administrator routes | Anonymous requests to `/Admin`, `/Admin/Events`, `/AdminUsers` and `/AdminCategories` → 302 Login. Participant-only and Organizer-only requests → 302 Access Denied. Administrator requests → 200. Administrator-only Registration endpoint request redirected to Access Denied → 403. | Protected Administrator and participant information remained restricted according to the requested workflow.      | PASS   |
| 5. Cross-owner cancellation       | Administrator, `POST /Admin/CancelEvent/7` → 302 with success feedback. Public Details returned 200 afterward and public search excluded the Cancelled Event.                                                                                                                          | Only Published → Cancelled changed. Owner, Category, remaining Event fields and both Registration rows persisted. | PASS   |
| 6. Ineligible cancellation        | Draft Event 8, Cancelled Event 9 and past Published Event 10 → 302 with controlled refusal. Missing Event ID → 404. Exact-start refusal verified through the prescribed fixed-clock HTTP test.                                                                                         | Ineligible Event rows unchanged. Exact-start test confirmed unchanged status and owner.                           | PASS   |
| 7. Anti-forgery rejection         | Administrator, tokenless `POST /Admin/CancelEvent/11` → 400.                                                                                                                                                                                                                           | Complete Event row unchanged.                                                                                     | PASS   |
| 8. Organizer grant and removal    | Authorized grant/remove POSTs → 302 with success feedback. Duplicate operations produced controlled feedback; unknown IDs → 404. Fresh session reached Manage after grant and received Access Denied after removal.                                                                    | Event 12, target account identity and Administrator memberships persisted.                                        | PASS   |
| 9. Category uniqueness            | Valid Create/Edit → 302. Case-variant `technology` and conflicting `ARTS` → 200 with field errors and retained attempted input. Unchanged-name Edit succeeded.                                                                                                                         | Valid rename retained Category 6 and its association with Event 13. SQL uniqueness probe returned 2601.           | PASS   |
| 10. Category deletion             | Confirmation GETs → 200 without deletion. Referenced Category POST → 302 with in-use feedback. Unused Category deleted through valid POST.                                                                                                                                             | Referenced Category and Event retained. Direct SQL deletion refused with 547. Unused Category 5 removed.          | PASS   |
| 11. Inherited regressions         | Public search/filtering, 10/25/50 paging, retained criteria, Cancelled Details, Participant Register/Mine/Cancel, anti-forgery Logout and Organizer Edit/Publish/Cancel/Delete verified.                                                                                               | SQL confirmed the expected Registration and Event lifecycle changes.                                              | PASS   |
| 12. Accessibility spot check      | Edge at 375 and 1280 px. Tab/Shift+Tab, visible focus, labeled Name field, keyboard activation of confirmation POST, success and validation feedback, and no horizontal overflow observed. Project-owned `site.css` loaded.                                                            | Verification used disposable records; no original Development data mutation.                                      | PASS   |

**Manual scenario result:** 12/12 passed, including the exact-start boundary supported by fixed-clock authenticated HTTP evidence rather than a separate live-clock browser experiment.

### Supplemental Administrator Pagination Verification

| Verification                                      | Observed result                                                                        | Status |
| ------------------------------------------------- | -------------------------------------------------------------------------------------- | ------ |
| Empty, one, exact-full and one-over-full datasets | Correct pagination behavior for 0, 1, 10 and 11 Events                                 | PASS   |
| Application-wide oversight                        | 57 mixed-owner and mixed-status Events                                                 | PASS   |
| Stable ordering                                   | Identical Event start times resolved by Event ID order                                 | PASS   |
| Allowed page sizes                                | Correct bounded results and displayed ranges for 10, 25 and 50                         | PASS   |
| Pagination controls                               | First, Previous, Next and Last appeared where applicable                               | PASS   |
| Explicit invalid page size                        | HTTP 400                                                                               | PASS   |
| Malformed and nonpositive page inputs             | Normalized to the appropriate first page                                               | PASS   |
| Above-range page input                            | Normalized to the last available page                                                  | PASS   |
| Selected-page cancellation                        | Event 31 cancelled from page 2 at page size 25; HTTP 302 retained `page=2&pageSize=25` | PASS   |
| Persisted cancellation state                      | Only the Event status changed                                                          | PASS   |

### Supplemental Role Navigation and Privacy Verification

| Verification                                   | Observed result                                                                                                       | Status |
| ---------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- | ------ |
| Administrator-only oversight                   | Event cards displayed without View Registrations links                                                                | PASS   |
| Administrator-only direct Registration request | Authorization refusal                                                                                                 | PASS   |
| Dual-role oversight                            | View Registrations link and authorized foreign Registration destination available                                     | PASS   |
| Dual-role return navigation                    | Return link to Administrator Event Oversight available                                                                | PASS   |
| Organizer-only owned navigation                | Registration links and destinations available for owned Draft, Published and Cancelled Events                         | PASS   |
| Organizer-only foreign request                 | HTTP 404 without participant information disclosure                                                                   | PASS   |
| Privacy notice                                 | `GET /Home/Privacy` → 200; displayed notice matched the observed account, Registration and role-based access behavior | PASS   |

The Privacy notice distinguishes Organizer-owned participant visibility, the explicit dual-role foreign-owner read exception and Administrator-only exclusion from that Registration endpoint. It describes the classroom application's access behavior rather than claiming an institutional retention or legal privacy policy.

### Final Checkpoint

The completed Lesson 08 solution provides:

- Protected Organizer Registration oversight with the explicit dual-role read exception.
- Read-only participant information, persisted current counts and derived remaining capacity.
- Registration management links across owned Event statuses.
- Administrator dashboard and bounded application-wide Event oversight.
- Guarded cross-owner cancellation using the inherited clock.
- Existing-user Organizer membership management through Identity.
- Category Create, Edit and Delete workflows with constrained input.
- Case-insensitive Category uniqueness and restrictive Event relationships.
- Reviewed and applied Category migration.
- Role-aware navigation, management styling and updated Privacy notice.
- Additional relational and authenticated HTTP regression coverage.

The final application built successfully, ran over HTTPS during verification, passed all 90 automated cases and satisfied the twelve prescribed manual scenarios together with the supplemental checks.

**Final checkpoint: PASS for the Lesson 08 slice.**

### Verification Notes and Deferred Boundaries

- The concurrent Participant Registration cancellation versus Organizer Edit of the Event start time remains outside the proven Lesson 08 concurrency guarantees and is deferred to Lesson 09.
- Administrator cancellation versus concurrent Event Edit is not yet coordinated through the Event-row locking protocol. This stronger cross-workflow consistency guarantee remains deferred to Lesson 09.
- Organizer membership changes were verified using fresh authenticated sessions. Immediate refresh or revocation of all existing authentication cookies was not established.
- The supplied Administrator role-management implementation permits an Administrator to grant Organizer membership to an existing account, including the Administrator's own account. The current-request authorization boundary therefore does not establish independently enforced separation of duties.
- The dual-role Registration read exception was not extended to foreign-owner Organizer mutations.
- The accessibility observations are a browser and keyboard spot check, not formal accessibility compliance certification.
- Final production security, performance, browser compatibility, deployment and project-wide acceptance evidence remain open for subsequent lessons.
- Optional exercises were not implemented. No Lesson 09 hardening changes were introduced.

### Database Verification and Cleanup

The original Development database was inspected before and after independent verification.

The original before-and-after data digests matched, including Events, Categories, users, roles, memberships, Registrations and migration history.

All seven inherited Events retained their values, `seed-organizer-001` ownership and Category associations:

| Event ID | Event title                     | Category ID |
| -------- | ------------------------------- | ----------: |
| 1        | Library Research Night          |           1 |
| 2        | Career Networking Lunch         |           3 |
| 3        | Welcome Mixer Planning Draft    |           2 |
| 4        | Outdoor Movie Night             |           2 |
| 5        | Alumni Panel Archive            |           3 |
| 6        | Lesson 05 Verification Workshop |           1 |
| 7        | Campus Robotics Forum           |           1 |

The four expected migrations remained applied. The Category uniqueness index, inherited Event constraints, restrictive relationships and Registration integrity rules remained intact.

Verification application processes, disposable databases, temporary browser profiles, synthetic verification data, scripts and logs were removed.

| Final cleanup verification               | Observed result |
| ---------------------------------------- | --------------- |
| Fixture-owned test databases remaining   | 0               |
| Disposable Lesson 08 databases remaining | 0               |
| Open verification write transactions     | 0               |
| Original Development records preserved   | PASS            |
| Git whitespace check                     | PASS            |

---

## Lesson 09 — Hardening, Regression Testing, and Release Engineering

### Verification Context and Implementation Scope

Local verification ran December 4, 2026 (UTC−04) against the accepted Lesson 08 parent `acac1c6659912e0eda9f6fcd0419421505591dec` plus the verified Lesson 09 working tree. Windows 10.0.26300, .NET SDK 10.0.400, runtime 10.0.11, `net10.0`, EF Core and Identity 10.0.13, SQL Server LocalDB 17.0.1000.7.

The slice adds generic non-Development errors, an account POST limiter, metadata-only HTTP logging, bounded security events, explicit application time, and shared Event-row locking for seven writers. Existing SQL Server, Identity, ownership and pagination contracts were preserved. No new schema migration. See the [SRS and operational control records](docs/Project1-Traceability.md). SRS v1.3.3 remains the approved baseline and v1.4.0 / CR-005 remains proposed, despite the Lesson 09 wording.

### Automated Verification

| Verification                  | Observed result |
| ----------------------------- | --------------: |
| Release build errors          |               0 |
| Release build warnings        |               0 |
| Inherited automated cases     |              90 |
| Additional automated cases    |              25 |
| Total discovered cases        |             115 |
| Total executed cases          |             115 |
| Passed                        |             115 |
| Failed                        |               0 |
| Skipped                       |               0 |
| Authored test methods         |              63 |
| Local test execution duration |  9.7989 minutes |

#### Automated Test Inventory

| Test class               | Executed cases |  Passed |
| ------------------------ | -------------: | ------: |
| AuthenticationHttpTests  |              8 |       8 |
| EventsControllerTests    |             15 |      15 |
| EventsHttpTests          |              3 |       3 |
| OrganizerEventHttpTests  |             85 |      85 |
| RegistrationServiceTests |              4 |       4 |
| **Total**                |        **115** | **115** |

#### Additional Regression Coverage

| Test method                                                         |  Cases | Result   |
| ------------------------------------------------------------------- | -----: | -------- |
| EventWriters_ForcedSqlLockOrder_PreservesInvariants                 |     10 | PASS     |
| AccountLimiter_SeparatesActionsAndAddresses_AndReplenishes          |      1 | PASS     |
| UnexpectedFault_UsesNeutralUncachedErrorAndMetadata                 |      2 | PASS     |
| PrivilegedActions_LogTrustedActorAndOutcomesWithoutRosterDisclosure |      1 | PASS     |
| ApplicationClock_ConvertsUtcUsingConfiguredZone_AndRejectsDst       |      1 | PASS     |
| ApplicationStartup_RejectsUnavailableOrDstTimeZone                  |      3 | PASS     |
| ConfiguredApplicationClock_AgreesWithRegistrationControlsAtStart    |      3 | PASS     |
| SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData            |      3 | PASS     |
| CancelledEvent_IsUnavailable                                        |      1 | PASS     |
| **Total**                                                           | **25** | **PASS** |

The Release build took 3.30 seconds. The three seed cases and Cancelled Event refusal are new Lesson 09 evidence. The Lesson 02 manual seed evidence keeps its original provenance.

### Manual Verification

All 21 prescribed scenarios passed using isolated synthetic data. The browser spot checks are recorded separately.

| # | Scenario | Observed result | Status |
| ---: | --- | --- | --- |
| 1 | Unexpected error | Temporary Index fault and direct `/Home/Error` returned 500 with neutral text and recovery link. Clean Release showed a correlation reference. Temporary code removed. | PASS |
| 2 | Public catalog eligibility | Future Published Events appeared. Draft, Cancelled and past Events were excluded. | PASS |
| 3 | Search, filter and bounded pagination | Title/location and Category filters matched. Sizes 10/25/50, navigation and retained criteria checked with 57 matching Events. | PASS |
| 4 | Invalid/out-of-range page and no-results | Malformed, zero and negative pages normalized. Above-range page clamped. Empty results suppressed Next. Invalid size returned 400. | PASS |
| 5 | Published and Cancelled Details | Both returned 200. Cancelled Details showed Registration unavailability. Draft returned 404. | PASS |
| 6 | Visitor authentication transition | Participant route redirected to Login with local return. Login opened it and antiforgery Logout restored the challenge. | PASS |
| 7 | Participant Registration and duplicate | First POST confirmed and persisted. Duplicate was refused and SQL retained one row. | PASS |
| 8 | Participant cancellation and persistence | Owned row disappeared from the refreshed list and SQL. Another participant’s row remained. | PASS |
| 9 | Last-seat and capacity guard | Full Event refused the second request and kept one row. Final-seat and below-count regressions passed. | PASS |
| 10 | Organizer ownership and lifecycle | Create, Edit, Publish, Cancel and Draft Delete persisted as expected. Foreign Organizer mutations returned 404 and left rows unchanged, including with dual roles. | PASS |
| 11 | Organizer Registration oversight | Owner and eligible dual-role reads returned 200. Ordinary foreign read returned 404. SQL matched 4 capacity, 2 registered and 2 remaining. | PASS |
| 12 | Administrator access, authority and Event cancellation | Anonymous and non-admin requests redirected to Login and Access Denied respectively. Administrator requests returned 200. Cross-owner cancellation changed status only. | PASS |
| 13 | Organizer role grant/removal | Fresh sign-ins reflected membership changes. Duplicate commands gave feedback, missing IDs returned 404, and ownership persisted. | PASS |
| 14 | Category uniqueness and deletion | Case variants were refused, unchanged-name Edit passed, referenced deletion was refused and unused deletion succeeded. Direct SQL returned 2601 and 547. | PASS |
| 15 | Form feedback and protected POSTs | Invalid Create/Edit retained input with 200 and no writes. Missing antiforgery returned 400. | PASS |
| 16 | Account POST request budget | Live 429 advertised a 60-second retry and the next eligible attempt succeeded. Isolated HTTP test confirmed no account row on rejected Register. | PASS |
| 17 | HTTP metadata logging and redaction | Restricted capture showed GET 200, account POST 429 and handled fault 500 with the required fields and sensitive-value exclusions. | PASS |
| 18 | Identity lockout and account-policy review | Generic invalid Login feedback. Access failure count and lockout timestamp unchanged. | PASS |
| 19 | Dependency and tracked-input review | NuGet.org audit reported no direct/transitive advisories. Tracked-input inspection found no database, backup, cookie or roster exports. | PASS |
| 20 | Restricted log and data review | Fictional roster denial, role changes and error handling yielded bounded correlated metadata with no protected browser or captured-log disclosure. | PASS |
| 21 | Isolated database-outage handling | Disposable database offline produced generic 500 and restricted diagnostics. Brought it online for cleanup and removed it. | PASS |

### Coordinated Event Mutation Verification

All ten schedules passed. Each opposing SQL session waited on the observed Event lock holder, the gate released in `finally`, and each POST returned 302. A fresh SQL context verified committed state. The fixed clock was April 15, 2026, 12:00 UTC−04. Ownership persisted and no capacity or duplication invariant was violated in these schedules. Administrator cancellation preserved `page=2&pageSize=25`. The separate Lesson 07 lock-gate record retains its original evidence.

| Operation pair | First lock holder | Committed outcome |
| --- | --- | --- |
| Edit / Publish | Edit | Past start and capacity 40 committed. Publish refused. Draft, zero rows. |
| Edit / Publish | Publish | Publish succeeded, then Edit updated the Published row. Capacity 40, zero rows. |
| Edit / Organizer Cancel | Edit | Past start committed. Cancel refused. Published, capacity 40, zero rows. |
| Edit / Organizer Cancel | Organizer Cancel | Cancelled. Edit refused. Original start and capacity 30 retained. |
| Edit / Administrator Cancel | Edit | Past start committed. Cancel refused. Published, capacity 40, zero rows. Page state retained. |
| Edit / Administrator Cancel | Administrator Cancel | Cancelled. Edit refused. Original start, owner and capacity retained. Page state retained. |
| Edit / Participant Cancel | Edit | Past start and capacity 2 committed. Registration cancellation refused. Both rows retained. |
| Edit / Participant Cancel | Participant Cancel | Owned row removed. Edit accepted capacity 1 with the other Registration intact. |
| Register / Organizer Cancel | Register | Registration committed before cancellation. One row retained at capacity 1. |
| Register / Organizer Cancel | Organizer Cancel | Cancelled before Register. Registration refused, zero rows. |

### Browser Compatibility and Accessibility

Edge 158.0.4370.45 and Brave 158.1.100.62 independently exercised Visitor, Participant, Organizer and Administrator workflows at 375 and 1280 px. Both use Chromium. Tab/Shift+Tab, visible focus, Enter pagination, Space submission, associated labels, validation, confirmation, and responsive layout were observed. The positive workflows had no browser console errors. Formal accessibility certification and live-host verification remain open.

### Performance Verification

Single sequential Node 26.13.1 HTTPS client on local published Release with 500 Events and 2,000 Registrations. Times measure complete response retrieval.

| Request | First (ms) | Seven warm requests (ms) | Warm median (ms) |
| --- | ---: | --- | ---: |
| `GET /Events` | 3175.10 | 169.36, 67.39, 15.33, 14.60, 14.68, 12.20, 14.49 | 14.68 |
| `GET /Events/Details/6` | 146.46 | 15.06, 7.75, 9.50, 6.24, 8.59, 7.57, 8.26 | 8.26 |

Earlier filtered browse at size 25 had a 20.31 ms warm median. Public eligibility, search and Category predicates preceded SQL count and bounded retrieval ordered by start and Event ID. Administrator paging used its separate all-owner/all-status scope. **NFR-PER-002 verified locally. NFR-PER-001 PARTIAL.** The first unfiltered browse exceeded two seconds and the approved environment remains pending.

### Security and Operational Verification

- Five Login or Register POSTs per minute per resolved MVC action and remote IP. Equivalent route variants shared a budget. Independent action/address budgets, replenishment, 429 and Retry-After were observed. Rejected Register wrote no user row. Untrusted forwarding did not reset the quota.
- HTTP capture contained method, path, final status and duration for 200/429/500. The capture excluded fictional sensitive values. Structured events recorded trusted actor, action, target, outcome, trace and UTC time for privileged actions and refusals, with bounded failed-Login metadata.
- Provisional `SA Western Standard Time` used UTC−04 even with an underlying UTC zone. Registration control and POST agreed before, at and after start. Blank, invalid and DST-observing settings were rejected at startup.
- Identity ticket used Secure, HttpOnly, SameSite=Lax, Path=/ and no Expires or Max-Age. The same ticket reached the protected route after same-user restart. A new anonymous request redirected. Loopback responses had no HSTS, CSP, frame-protection, nosniff or Referrer-Policy headers.
- The released application delivered fingerprinted CSS with ETag, conditional 304 and compression. Plain CSS was 9,156 bytes, Brotli 1,574 bytes and the gzip-requested response 1,908 bytes. The isolated CSS change changed its URL fingerprint and was restored.
- NuGet.org reported no vulnerable direct or transitive packages for either project. Local tracked-input and secret-boundary inspections were completed. Production policy and host controls remain in [Production Readiness](docs/Production-Readiness.md).

### Recovery and Incident Verification

The [rehearsal record](docs/Recovery-and-Incident-Response.md#5-recovery-rehearsal-record) identifies the isolated 500-Event/2,000-Registration source and restore target. Backup used COPY_ONLY and CHECKSUM at December 4, 2026, 23:05:16 UTC−04. RESTORE VERIFYONLY passed, restoration succeeded, and data and constraints matched. The scoped runtime probe read 500 rows, updated one within a rollback, and received SQL error 262 on CREATE TABLE.

An Administrator self-granted Organizer. The pre-grant ticket stayed denied, a fresh dual-role ticket could read the foreign roster, and membership removal left the old dual-role ticket usable. A fresh ticket was denied. Trusted audit fields supported the incident walkthrough. Immediate ticket revocation and institutional recovery/response policies remain open.

### Local Release Artifact

`CampusEvents-Release.tar`, 83,900,928 bytes. SHA-256 `500b4dc946967d627e75f12a6094aa653e05d0fd34b72957ad1c3fe47eb06740`. Source was the accepted Lesson 08 parent plus the verified, then-uncommitted Lesson 09 working tree.

### Continuous Integration Verification

Workflow `.github/workflows/cems-ci.yml`, Windows runner. This evidence is from the supplied GitHub review. The local TAR and CI ZIPs have separate provenance and digests.

| Workflow run | Source revision / synthetic build revision | Tests passed / failed / skipped | Artifacts |
| --- | --- | --- | --- |
| [Initial success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47474540421), PR #1 | `d44b4f8df4f1793c4c2741662ecd15ae5efdeb80` / `1945b23392379534bd3ceb746dc62807a9f346cc` | 115 / 0 / 0 | `cems-test-results-47474540421`, `cems-release-1945b23392379534bd3ceb746dc62807a9f346cc`. Inner `cems-release.zip` SHA-256 `E52D9EA654F53F5DE0C9C74B57CBA1ABEEBF7B2FB0E8944FCCDB077FEF56D3FC`, matched by independent download and hashing with `certutil`. |
| [Intentional failure](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47476390411), PR #2 | `77836ec9aaea4f90e9339050106e7cf514d968b7` / — | 115 / 1 intentional / 0 | `cems-test-results-47476390411`. Release publication, packaging and upload skipped. Zero Release artifacts. |
| [Restored success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47477687069), PR #2 | `d490302e38e40dfc05c0f0febc8e90153122bec2` / `5be091b8ee28a67b974d08cb8ac195b10aa41d3f` | 115 / 0 / 0 | `cems-test-results-47477687069`, `cems-release-5be091b8ee28a67b974d08cb8ac195b10aa41d3f`. Inner ZIP SHA-256 `6A62D562FE6814869BDB0976DE53E925925876FD55CDCE8F402DCDF0D14F1A44`, from the CI log. |

[Preliminary success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47476200873) preceded the intentional failure commit on the disposable branch.

Initial workflow/test durations were 9m 54s / 8m 18s. Intentional failure durations were 9m 13s / 7m 40s. The intentional `RegistrationServiceTests.TemporaryCiFailureGate` exited 1 after restore/build succeeded and TRX was uploaded. The gate passed by preventing Release. The temporary test produced an xUnit analyzer warning. The restored test run took 8m 7s and the reviewed branch comparison showed zero tracked-file differences from the original implementation. Keep both disposable commits out of lesson-09 and main. The GitHub Node.js 20 deprecation warning for `actions/upload-artifact@v4` was nonblocking.

### Database Verification and Cleanup

Original `CampusEventsDb` remained read-only with 7 Events, 3 Categories, 3 Identity users, 2 roles, 2 memberships, 0 Registrations and 4 migrations. Before/after SHA-256 matched `89E73E425F1DB8B09C82BD840FC3034402AC259F4E8FA2E4DD3940BE277A9340`. Final counts were zero fixture databases, disposable Lesson 09 databases, open verification write transactions, verification listeners and temporary verification directories.

### Checkpoint and Deferred Boundaries

The local build, startup and regressions, prescribed manual scenarios, controlled SQL schedules, browser checks, diagnostics, isolated recovery, Release, and CI failure-gate checks passed for Lesson 09. PR #1 integration and documentation-revision validation remain pending. Production promotion remains a no-go pending host approval, migration and runtime authorities, live smoke tests, production security controls, institutional policies and approved-environment performance. Lesson 10 and optional exercises remain outside this slice.

## Lesson 10 — Cloud Deployment, DevOps, and Midterm Delivery

### Evidence context

The Azure for Students hybrid deployment uses Windows App Service `cems-jmt` in `rg-cems` and Azure SQL `cemsdb`. The implementation checkpoint is `28f026d`. The first automatic production deployment used main revision `87fbb88059d9ee4441c7fb3c930a6409de0a9265`. PR #5 subsequently deployed `64a927bc389d05265d995f6c3820e11d7916b0a8`. [Production URL](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net) · [Production catalog](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net/Events).

The corrected local build had zero warnings and errors. **115/115** LocalDB regression tests and **13/13** Administrator bootstrap checks passed. Local CLI evidence included hidden credentials, password policy, transaction rollback, concurrent initialization and Development data preservation.

[Lesson 10 PR CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47594689188) passed. The [deployment run](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) recorded 115 passed, zero failed and zero skipped on the Windows LocalDB runner. Checksum, OIDC login, deployment and live HTTPS smoke passed. The downloaded inner Release ZIP independently matched SHA-256 `FC306545834AE075C58126F829A2FB6B67815EBEF11C7E59594B98C3B4C64112`. [Intentional failure CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47597219288) failed tests, retained test evidence and skipped packaging and upload. [Restored CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47598198106) passed.

### SRS traceability matrix update with evidence

| Requirement / Use case | Implementation | Verification / observed evidence | Status | Notes |
|---|---|---|---|---|
| UC-001, FR-SRH-001–009, AC-001 | Events catalog and Details | Hosted search, Category, combined criteria, empty state and controlled 400/404 verified. Draft/started Events were excluded. Direct previously Published Cancelled Details remained visible. The populated follow-up verified both pages at size 10 and all 11 rows at sizes 25 and 50. First, Previous, Next and Last retained the active criteria. | PASS | December 6 follow-up used retained Events 24–34 and the rendered Event card links. |
| UC-002, FR-ACC-001–007, AC-002 | Account forms and Identity | Hosted registration, validation, duplicate/wrong-password feedback, safe return URL, role navigation, login/logout and protected challenges passed. Tokenless POST returned 400. | PASS | Duplicate refusal was verified after an initial 429 and the rate-limit window. |
| UC-003–004, FR-REG-001–008, AC-004–005 | Registration service and personal registrations | Last seat changed 1→0. Duplicate/full/Draft/Cancelled/started cases were refused. Foreign cancellation returned 404. Own cancellation released capacity and persisted. After-start cancellation preserved the registration. | PASS | Sequential hosted checks. Isolated concurrency evidence remains in earlier lessons. |
| UC-005, FR-EVT-001–011, BR-AUT-002, AC-003 | Organizer lifecycle and ownership | Hosted owned Draft create, edit, publish, cancel, permitted deletion and validation passed. Ordinary and dual-role foreign mutations were refused. Hosted owner-only refusals were confirmed, including a positive capacity reduction below two current registrations. | PASS for reachable hosted flows | Deleting a Draft with pre-existing registrations remains isolated-only evidence. The normal app rejects Draft registration and has no unpublish transition. |
| UC-006, BR-AUT-002/004, AC-006 | Organizer roster | Owner saw the fictional registration and counts. Foreign Organizer got 404 and Administrator-only got 403. A freshly authenticated dual-role session read the foreign roster with HTTP 200, one participant, capacity 2 and one remaining place. | PASS | The roster exposed zero mutation forms. The Organizer grant was removed, and a fresh Administrator-only session again received 403. |
| UC-007, FR-ADM-001–002/005–007, AC-007 | Administrator management | Grant/removal passed in fresh sessions. Category create, rename and unused deletion succeeded. Duplicate and referenced deletion refused. | PASS | Original Administrator preserved. Temporary follow-up grants removed. |
| UC-008, FR-ADM-001/003–004, AC-007 | Administrator oversight | Cross-owner oversight. Eleven Events gave 10+1 at size 10 and 11 on one page at sizes 25/50. Invalid size returned 400. Malformed/out-of-range pages normalized. Eligible cancellation kept the original owner. Repeat/started cancellations refused. | PASS | Transient Admin paging Drafts removed. |
| NFR-SEC-001–005, AC-009/011 | Authorization, Identity, MVC antiforgery and error handling | Hosted HTTPS, HSTS, secure Identity cookie, protected routes, tokenless POST 400 and generic error responses observed. | PARTIAL | Sampled NFR-SEC-003 passed. Antiforgery Secure is optional hardening. Host startup logs and Data Protection evidence are open. |
| NFR-ACC-001–003, NFR-COM-001–002, AC-011 | Views, navigation and styles | Edge 158.0.4370.61 and Brave 158.1.100.62 passed public compatibility spot checks. Labels, landmarks, focus and 1366×768 / 390×844 layouts were observed. | PARTIAL | Two-browser spot check passed. Populated pager keyboard evidence remains open. |
| NFR-PER-001–002, AC-011 | Public bounded query | Hosted catalog 0.507–0.833 s and Details 0.497–0.625 s, all HTTP 200 over three samples each. Earlier catalog timed out after 30.014 s and then returned in 19.891 s. | PARTIAL | Prior local SQL evidence supports bounded retrieval. Approved representative hosted timing remains open. |
| AC-008, NFR-REL-001–003 | Relational data and host lifecycle | Refresh/new-session checks passed. After the successful PR #5 automatic deployment, the protected fixture digest matched. Event 4 kept its owner, Published status, capacity 2, one current registration and one remaining place. | PASS | Manual restart was deferred after SQL preflight login error 18456. The ordinary redeployment supplied the persistence evidence. |
| AC-010 | Relational and HTTP suite | 115/115 local and 115/115 deployment CI. Intentional failure blocked artifact creation and restored CI passed. | PASS | Local and CI evidence are identified above. |
| AC-012 | Hybrid deployment and live scenarios | Tested ZIP, OIDC, deployment and HTTPS smoke succeeded. | PARTIAL | Prescribed hosted acceptance remains open. |
| AC-013 | README and operational docs | Exact live URL and actual clone/build/deploy path documented. | PASS | See [Lesson 10 handoff](docs/Operations-SOP.md#lesson-10-hybrid-deployment-handoff). |

### Submission closeout

The rubric requires a public repository with README and RTM, the 5–7 minute deployed demo covering UC-001–008 and successful CI/CD, and the 10–15 minute code walkthrough. Both videos require reviewed captions. Lesson 10 additionally prescribes a hosted dual-role check, ordinary restart **or** redeploy persistence and startup/Data Protection review. NFR-ACC-002 requires keyboard access to populated paging and NFR-PER-001 requires representative, single-user approved-environment timing. Exhaustive hosted edge-case repetition, a third browser, live concurrency or fault injection, and repeated restarts are additional coverage. The concurrent last-seat and injected-fault rubric demonstrations are bonus items.

### Mandatory verification follow-up

| Scenario | Actual result | Status |
|---|---|---|
| UC-001 / AC-001 / NFR-ACC-002 | At this earlier checkpoint, the hosted catalog returned HTTP 200 with zero eligible Events and no Next link. No authorized Organizer session or populated paging fixtures were available. The earlier populated first-page range and filter-preserving Next/Last links remain valid evidence. | PARTIAL at this checkpoint — superseded by the December 6 populated pager PASS below |
| UC-006 / BR-AUT-002, BR-AUT-004 | The earlier hosted owner and foreign Organizer results stand. Lesson 09 recorded isolated dual-role foreign roster access. No authorized hosted dual-role session was available in this follow-up. | PARTIAL — hosted dual-role read and mutation refusal NOT EXECUTED |
| NFR-PER-001–002 | Lesson 09 local published Release contained 500 Events and 2,000 Registrations. First catalog 3,175.10 ms and warm median 14.68 ms. First Details 146.46 ms and warm median 8.26 ms. The Lesson 10 small-hosted-workload samples remain above. | PARTIAL — no evidence of formal approval of the earlier dataset/environment or access to an approved representative hosted workload |
| Lesson 10 production migration history | Operator verified all four expected migration IDs in `cemsdb`, each with EF Core 10.0.13. Prior isolated LocalDB migration evidence remains above. See the [verified migration IDs](docs/Operations-SOP.md#verified-production-sql-and-firewall-evidence). | PASS |
| Lesson 10 production runtime authority | Operator verified that `cems_runtime` belongs only to `db_datareader` and `db_datawriter`. Under impersonation, effective SELECT/INSERT/UPDATE/DELETE returned 1 and CREATE TABLE/ALTER TABLE/ALTER SCHEMA returned 0. Hosted workflows also demonstrated positive DML. | PASS |
| Lesson 10 temporary firewall cleanup | Azure recorded deletion of the earlier client rule on December 5 at 20:41:29 UTC−04:00. The operator subsequently removed the Query Editor rule, confirmed only the two App Service rules remained, and verified the hosted Events catalog continued working. See the [verified firewall inventory](docs/Operations-SOP.md#verified-production-sql-and-firewall-evidence). | PASS |
| Lesson 10 isolated failed-migration stop | Against disposable LocalDB, real migration `20261205014300_EnforceCategoryNameUniqueness` failed on duplicate Category data with exit 1. History contained zero rows for it and the downstream deployment sentinel was skipped. After correcting the fixture, exit 0 recorded one migration row and invoked the local sentinel once. Fixture database removed. | PASS — isolated operator release-stop rehearsal |
| AC-008 redeployment baseline and result | The December 5 pre-redeploy protected snapshot showed Event 4 Published under its fictional owner, capacity 2, one current registration and one remaining place. [PR #5 deployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322) passed. The December 6 post-deployment fixture digest matched. | PASS |
| Hosted authentication continuity | The local browser process stopped during the wait. The original profile was reopened after deployment without a fresh sign-in. `/Admin` returned 200 with Administrator, and the Identity cookie attributes matched. | PASS for observed ticket continuity. Direct key-store and application startup log inspection NOT EXECUTED. |

### December 6 hosted pagination follow-up

The earlier harness stopped on populated page 1. This follow-up used the rendered `article.event-card .event-card-title a` elements and read the numeric range from the result summary. One fictional Coordinator published Events 24–34 in Campus Engagement, Category 3. All 11 remain Published for the graded demonstration. The Coordinator's Organizer grant was removed, and the Administrator user list confirmed ordinary access. The original Administrator account and role assignments were preserved.

| Scenario | Actual hosted evidence | Status |
|---|---|---|
| UC-001 / AC-001, page size 10 | Edge followed Next to page 2, Previous to page 1, Last to page 2 and First to page 1. All returned HTTP 200. Page 1 showed Events 24–33, results 1–10 of 11. Page 2 showed Event 34, result 11 of 11. Search, Category and page size were retained in all four links, requests and rendered controls. | PASS |
| UC-001 / AC-001, page sizes 25 and 50 | The catalog form retained the search and Category as each size was selected. Both sizes returned HTTP 200 and Events 24–34 on page 1 of 1. No pager was shown. | PASS |
| NFR-ACC-002, populated pager | Tab reached pager links with visible focus. Shift+Tab moved from Last to Next, and Enter activated each of Next, Previous, Last and First. | PASS for the hosted pager |
| UC-006 hosted dual-role follow-up | No approved additional-Administrator provisioning and revocation procedure was available at this checkpoint. The existing Administrator was used only to manage the fictional Organizer and Category. | NOT EXECUTED at this checkpoint — superseded by the authorized original-account verification below |

[Public demonstration catalog](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net/Events?search=Campus+Discovery+Week&categoryId=3&pageSize=10).

### December 6 hosted dual-role and Azure inspection

| Scenario | Actual evidence | Status |
|---|---|---|
| UC-006 foreign roster and counts | The original Administrator received 403 before the grant. After the authorized temporary Organizer grant and fresh private sign-in, `/Events/Registrations/4` returned 200 with capacity 2, one current registration, one remaining place, one participant row and zero roster mutation forms. | PASS |
| BR-AUT-002 dual-role foreign mutations | Organizer Edit, Publish, Cancel and DeleteConfirmed POSTs for Event 4 all returned 404. The redacted Event details hash matched `03d632f0b67cc1a94560f5cdafdbab079bb001eeac35108e15dffe9ab0a9558d`. Its original owner, Published status and registration count remained unchanged. | PASS |
| Original Administrator role restoration | Organizer grant removed via the authorized interface. Fresh private sign-in showed only Administrator. Administration returned 200, foreign roster and Organizer management returned 403. The original Administrator role and credentials were preserved. | PASS |
| Production logging | Read-only configuration and available Windows event log inspected. Filesystem application logging is Error. HTTP sinks, app blob logging, detailed errors and failed request tracing were off. Zero Azure Monitor diagnostic log categories enabled. The Windows event log contained 70 events, including 18 ASP.NET Core Module events. Classification identified 9 startup-success and 8 shutdown markers, with zero matching startup-failure markers. | PARTIAL for application logging coverage — the application log directory returned 404, so Info-level audit delivery was not verified |
| Data Protection storage | Read-only SCM listing of `%HOME%\ASP.NET\DataProtection-Keys` returned 200 and counted one key file. Earlier PR #5 ticket continuity passed. | PASS for storage location and continuity — key contents and encryption-at-rest settings were not inspected |

### Production application audit logging and UC-005 refusal closeout

| Check | Actual result | Status |
|---|---|---|
| Windows startup diagnostics | The earlier Windows event log inspection classified 18 ASP.NET Core Module events, including nine startup-success markers and zero matching startup-failure markers. The deployed module is in-process and stdout capture is off. | PASS for startup diagnostic inspection |
| Production application audit delivery | Read-only inspection found no confirmed filesystem provider. A subsequent explicitly authorized capture changed the filesystem threshold from Error to Information. A catalog GET and controlled fictional login refusal both returned 200. All five SCM directory probes returned 404 and yielded zero matching files. App Service readback confirmed Error was restored and the other sampled logging flags matched the baseline. | PARTIAL — actual hosted application HTTP metadata/security-event delivery was not observed |
| UC-005 hosted owner-only refusals | Nonfuture publication and Draft cancellation were refused. Organizer Edit values and Draft status matched afterward. Event 36 kept capacity 3, two registrations and one remaining place when capacity 1 was refused. Repeat publish and Published deletion were refused. Cancelled Edit, Publish, Cancel and Delete were refused with unchanged data. Organizer cancellation after Event 35 started was refused and the Published row matched its baseline. | PASS for reachable hosted refusals |

See the [logging diagnosis and bounded verification configuration](docs/Production-Readiness.md#production-application-audit-logging-diagnosis).

See the [protected baseline and comparison sequence](docs/Recovery-and-Incident-Response.md#final-documentation-redeployment-baseline).

Both temporary registrations were removed, Event 36 was Cancelled, unused Draft 37 was deleted, and Event 35 remained Published after start with zero registrations. The temporary Organizer grant was removed and independently confirmed. The demo catalog returned all 11 Events 24–34. The earlier Draft-with-registrations deletion refusal remains isolated evidence.

### Final Lesson 10 publication audit

Earlier tables record their original checkpoints. This table records the final status for the named scope.

| Requirement or deliverable | Actual evidence | Status |
|---|---|---|
| UC-001–008 and NFR-ACC-002 | Hosted use cases, populated paging and keyboard operation, foreign roster exception, protected mutations and reachable lifecycle refusals were observed in the hosted checks above. The Draft-with-registrations refusal was exercised in isolation. | VERIFIED FOR LESSON SLICE |
| NFR-PER-002 | Lesson 09 SQL evidence showed eligibility, search and Category filtering before materialization, stable ordering and bounded pagination. | VERIFIED FOR LESSON SLICE |
| NFR-PER-001 and AC-011 | Warm local catalog median was 14.68 ms; first catalog request was 3,175.10 ms with 500 Events and 2,000 Registrations. Instructor approval of the representative environment remains unavailable. The small hosted samples are spot evidence. Production application audit delivery also remains unobserved. | PARTIAL |
| AC-012 | Initial and follow-up automated deployments passed with OIDC, verified ZIP checksums and HTTPS smoke tests. PR #5 established persisted data and same-session authentication. Final PR CI is required on the publication commit. Hosted application audit delivery remains open. | PARTIAL |
| AC-013 | The public repository contains the solution, application and test projects, four migrations, CI and CD, incremental lesson history, README, RTM and operational guides. Reproducible setup, database and hybrid deployment instructions and the live URL are present. | VERIFIED FOR LESSON SLICE |

The approved baseline remains SRS v1.3.3. CR-005 / v1.4.0 remains proposed. The documented dual-role behavior and any observed Administrator pagination do not establish approval of the change request. [Consolidated evidence](docs/Project1-Traceability.md#final-submission-audit).

## Consolidated final acceptance

The tables below roll up the approved SRS v1.3.3 and track the proposed v1.4.0 changes where applicable. Evidence includes local automated and manual checks and hosted observations. Historical lesson rows retain their checkpoint status. PASS applies within the recorded verification scope. CR-005 approval remains pending.

[Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped.

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`.

### Functional requirements and business rules

| Requirement IDs | Observed evidence | Final status |
| --- | --- | --- |
| FR-ACC-001–007 | Lesson 04 and hosted checks exercised signup, duplicate login identity, valid and invalid sign-in, sign-out, protected operations and local return flow. | PASS |
| FR-SRH-001–003, FR-SRH-005–007, FR-SRH-009 | SQL-backed catalog and Details, stable order, title/location search, Category filtering and no-results state. Automated page bounds and hosted populated 10/25/50 paging preserved criteria and sort. | PASS |
| FR-SRH-004, FR-SRH-008 | Published Details and availability, plus Cancelled direct-link status and registration refusal, were exercised in Lessons 06–07 and hosted checks. | PASS |
| FR-EVT-001–006 | Lessons 05–06 and hosted Organizer workflow verified owned Draft creation, required fields, validation, scoped management list and eligible edits. | PASS |
| FR-EVT-007–011 | Verified publication and public discovery, eligible cancellation and retained Cancelled Details, and Draft-only deletion. The dependent-registration delete refusal was verified in isolation. | PASS |
| FR-REG-001–008 | Lesson 07 and hosted flows verified confirmation, eligibility, duplicate/last-seat protection, My Registrations, cancellation and released capacity. | PASS |
| FR-REG-009–010 | Owner roster showed current participants, count and available capacity. Foreign Organizer access was refused. Proposed dual-role read access was separately observed. | PASS |
| FR-ADM-001–002, FR-ADM-004–007 | Lesson 08 and hosted checks verified Administrator access, Organizer role changes, cross-owner eligible cancellation and Category create/edit/delete with guards. | PASS |
| FR-ADM-003 | Application-wide oversight verified. The proposed bounded 10/25/50 behavior has local HTTP and populated hosted evidence. | PASS within observed scope. CR-005 approval pending. |
| BR-AUT-001–004 | Authenticated role gates, server-side mutation checks, foreign Organizer and dual-role mutation refusals, and Administrator cancellation boundary verified. | PASS |
| BR-EVT-001–005 | Invalid date order, nonfuture publication, invalid capacity and Category, and excluded public states exercised in Lessons 02–06 and hosted scenarios. | PASS |
| BR-EVT-006–010 | Cancellation cutoff, no republish, Draft delete guard, capacity floor and Cancelled edit/publish refusal were verified. The Draft dependency guard was exercised in isolation. | PASS |
| BR-REG-001–006 | Participant authentication, unique registration, capacity ceiling, eligibility, own-only cancellation and count removal verified. | PASS |
| BR-CAT-001–002 | Case-insensitive duplicate and referenced deletion refusals verified with database constraints and Administrator flows. | PASS |

### Non-functional requirements

| Requirement IDs | Observed evidence | Final status |
| --- | --- | --- |
| NFR-SEC-001–003 | Identity-backed authentication, action authorization, and antiforgery/negative HTTP checks. | PASS |
| NFR-SEC-004–005 | Secret-boundary and tracked history inspection, protected host settings and OIDC, safe controlled errors and neutral unexpected error response. Hosted application audit delivery is tracked separately below. | PASS within observed scope |
| NFR-PER-001 | [Lesson 09 measurements](#performance-verification) cover 500 Events and 2,000 current Registrations. First browse exceeded two seconds. [The local follow-up](#representative-performance-follow-up) measured both cold routes separately. Later hosted spot samples used a smaller dataset. Instructor approval for the representative environment remains unverified. | PARTIAL |
| NFR-PER-002 | SQL eligibility, search and Category predicates precede materialization. Stable ordered retrieval is bounded to the selected page. | PASS within observed scope |
| NFR-USA-001–004 | Role-specific navigation, validation and retained inputs, explicit destructive confirmation and visible outcomes observed in Lessons 05–09 and hosted workflows. | PASS |
| NFR-ACC-001–003 | Labels, headings and page state were checked in Lesson 09. Later hosted populated paging worked with Tab, Shift+Tab and Enter. | PASS within observed scope |
| NFR-REL-001–003 | Data persisted on refresh and normal redeploy. Negative tests verified unchanged state. SQL-backed capacity and concurrent last-seat checks passed. | PASS |
| NFR-COM-001–002 | Lesson 09 Edge and Brave and Lesson 10 hosted browser/viewport observations cover tested desktop and mobile widths and normal-content overflow. | PASS within observed scope |

### Acceptance criteria

| Criterion | Observed evidence | Final status |
| --- | --- | --- |
| AC-001 | Hosted public browse, search, filter, Details and populated pagination with retained criteria. Bounds and no-results behavior were exercised. | PASS |
| AC-002 | Registration, login, logout and protected access verified. | PASS |
| AC-003 | Hosted owned lifecycle and refusal flows passed. The dependent Draft deletion refusal was verified in isolation. | PASS |
| AC-004 | Eligible registration, My Registrations and own cancellation verified. | PASS |
| AC-005 | SQL-backed and hosted rule enforcement, with unchanged state following refusals. | PASS |
| AC-006 | Owner roster, foreign denial, and proposed dual-role read/owned mutation separation observed. | PASS |
| AC-007 | Hosted role/Category management, broad cancellation and populated oversight paging passed. CR-005 approval remains pending for the proposed scope. | PASS within observed scope |
| AC-008 | Refresh and fresh-session checks plus [PR #5 redeploy comparison](docs/Recovery-and-Incident-Response.md#pr-5-post-deployment-persistence). | PASS |
| AC-009 | Validation, Identity, authorization and lifecycle refusal feedback and controlled error behavior verified. | PASS |
| AC-010 | Final publication baseline and post-correction Release suite each passed 115 regressions. Registration and authorization coverage includes SQL-backed HTTP checks. See the seed correction result below. | PASS |
| AC-011 | Security, usability, accessibility, reliability and compatibility evidence is recorded above. The tested audit delivery is verified. Representative performance approval and timing acceptance remain open. | PARTIAL |
| AC-012 | PR #7 deployment succeeded on the Lesson 10 Azure for Students hybrid path. Earlier UC-001 through UC-008 hosted demonstrations and persistence evidence, plus the production audit capture below, verify deployment and hosted demonstration. Instructor approval of the specific environment is unconfirmed in the record. | VERIFIED for deployment and hosted demonstration. PARTIAL for formal acceptance pending environment approval evidence. |
| AC-013 | README covers prerequisites, configuration, migrations, build and tests. Operational files cover hybrid release and recovery. | PASS |

### Superseded checkpoint findings

- Earlier missing populated paging, keyboard navigation and hosted dual-role evidence were superseded by the December 6 hosted observations.
- The earlier unavailable restart or redeploy persistence evidence was superseded by the PR #5 data and same-ticket comparison. Its key-directory and startup-log inspection gap was superseded by the later read-only inspection. The separate manual restart remains NOT EXECUTED.
- The pending final publication CI and deployment were superseded by runs 47611090457 and 47612042023.
- The PR #7 production capture supersedes the earlier filesystem 404 and local-only audit results for the tested catalog and failed-login requests. [Production audit verification](#production-application-audit-acceptance).

### Lesson 02 automated seed regression

Lesson 02 v4.2.0 prescribes `DevelopmentSeedTests.SeedAsync_IsIdempotentWithEmptyAndPartialDevelopmentData`. The baseline test project lacked the prescribed class. Equivalent cases were in the Lesson 09 hardening tests. The correction moves the scenarios into the prescribed class and strengthens persisted snapshot comparisons without duplicating coverage. The three parameterized cases use freshly migrated, disposable SQL Server LocalDB catalogs via the existing fixture. They cover empty data, an existing Category and a foreign-owner Event with a seed title, and an existing Category with a retained seed-owner Event. Both initializer calls use fresh contexts. Persisted Category identities, owners, Event identities, titles, locations, start times and statuses are compared. The foreign-owner Event is explicitly checked to remain Draft after both calls. The focused Release rerun with the restored assertion passed 3, failed 0 and skipped 0 in 13 seconds. The preceding complete Release suite passed 115, failed 0 and skipped 0 in 8.7161 minutes. The required pull request CI will run the complete suite for the restored assertion. This supersedes the historical Lesson 02 NOT EXECUTED entry for the prescribed test, while preserving Lesson 09's historical evidence.

### Representative performance follow-up

NFR-PER-001 requires normal browse and Details within approximately two seconds with up to 500 Events and 2,000 current Registrations under approved single-user instructor conditions. Lesson 09 v4.0.0 calls for separate repeated browse and Details timings, with dataset, environment, tool, routes and warm-up documented.

A local Release published with .NET SDK 10.0.400 ran in Production mode on runtime 10.0.11 and Windows build 26300. It used a migrated, disposable SQL Server Express LocalDB 17.0.1000.7 catalog. The fixture created and counted 500 upcoming Published Events and four current Registrations per Event. A single sequential .NET 10 HttpClient retrieved complete responses over loopback HTTP. Each route had its own fresh Kestrel process. Timing began after the listening message. All responses were HTTP 200. LocalDB was already running after migration and fixture insertion. The regression suite ran on the same machine during this probe. The disposable catalog was dropped afterward.

| Route | Process start to listen (ms) | First request (ms) | Seven repeated requests (ms) |
| --- | ---: | ---: | --- |
| `GET /Events` | 652.00 | 1,821.00 | 82.20, 30.66, 6.02, 6.45, 6.29, 7.42, 6.46 |
| `GET /Events/Details/1` | 409.62 | 1,337.10 | 80.72, 30.45, 50.90, 15.71, 3.96, 4.21, 5.05 |

A separate timed browse trace measured 394.10 ms to listen, then 1,449.50 ms for the first response and 92.87 ms for the second. In the first server request, 741 ms elapsed from request start to EF Core's ContextInitialized event. This interval includes MVC and application work as well as first-use EF setup and does not isolate model initialization. Query compilation began 47 ms later. The first connection open took 117 ms while later pooled opens took approximately 0 to 1 ms. Another 276 ms elapsed from the first open completion to the first request finish, including query execution, additional queries and response rendering. The second server request finished in 86 ms. These observations show significant first-request work after the application was listening. They do not establish the exact cause of the earlier 3,175.10 ms request, which had no phase trace and used HTTPS. It remains part of the [historical timing record](#performance-verification). NFR-PER-001 remains PARTIAL pending instructor approval of the representative environment. No representative data was added to production.

### Production application audit acceptance

**VERIFIED for the tested scope.** The December 6, 2026 production capture on the PR #7 revision delivered catalog and failed-login HTTP metadata and the structured failed Login event to the App Service filesystem. The operator restored Error. Zero matches were reported for the synthetic email, password and search value. Framework static asset diagnostics included internal physical paths, so the evidence record retains only sanitized findings. [Capture details](docs/Production-Readiness.md#december-6-production-application-audit-verification).
