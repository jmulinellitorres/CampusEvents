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

SRS v1.3.3 is the approved baseline. The supplied SRS lists v1.4.0 / CR-005 as proposed. Statuses cover the observed Lesson 09 slice.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001, FR-SRH-001–FR-SRH-009, AC-001 | Public EventsController, EventSearchViewModel, Index and Details Razor views, SQL query | Cumulative regression tests and local public catalog checks passed. Eligibility, title/location search, Category filtering, 10/25/50 page sizes and pagination boundaries verified. | VERIFIED FOR LESSON SLICE | Deployed browse and Details verification remains pending. |
| UC-002, FR-ACC-001–FR-ACC-007, AC-002 | Identity controllers, registration, login, Logout and cookie configuration | Authentication HTTP tests passed. Local account workflows, protected routes, local return destinations and generic refusal behavior verified. | VERIFIED FOR LESSON SLICE | Production authentication and session controls require host verification. |
| UC-005, FR-EVT-001–FR-EVT-011, BR-EVT-001–BR-EVT-010, AC-003 | Event forms, owner-scoped actions and lifecycle transitions | Organizer Create, Edit, Publish, Cancel and eligible Draft Delete verified. Foreign-owner mutations refused. Ordered concurrent lifecycle cases passed. | VERIFIED FOR LESSON SLICE | Ownership and lifecycle rules preserved. Live verification pending. |
| UC-003, UC-004, FR-REG-001–FR-REG-008, AC-004 | Registration service/controller and My Registrations | First Registration, duplicate refusal, owned cancellation, exact-start eligibility and capacity-sensitive behavior verified through SQL Server and authenticated HTTP evidence. | VERIFIED FOR LESSON SLICE | Live registration and persistence checks pending. |
| BR-REG-002–BR-REG-004, BR-EVT-009, BR-CAT-001–BR-CAT-002, AC-005 | SQL Server constraints, Registration transaction, shared EventWriteLock protocol and Category guards | Relational integrity checks, final-seat tests, ten forced lock-order cases, Category uniqueness and restrictive relationship checks passed. | VERIFIED FOR LESSON SLICE | SQL contention was observed directly; persisted invariants were inspected using fresh contexts. |
| UC-006, FR-REG-009, FR-REG-010, AC-006 | Organizer Registration view and authorized Event-first query | Owned Registration oversight and explicit Organizer+Administrator foreign-owner read exception verified. Ordinary foreign-owner access refused. | VERIFIED FOR LESSON SLICE | Administrator-only accounts remain excluded from this Organizer endpoint. Foreign-owner mutations remain prohibited. |
| UC-007, UC-008, FR-ADM-001–FR-ADM-007, AC-007 | Administrator Events, Organizer membership and Category management | Administrator authorization, cross-owner cancellation, owner retention, role grant/removal and Category integrity verified. | VERIFIED FOR LESSON SLICE | Fresh authentication required to establish updated role claims. Production smoke verification pending. |
| NFR-REL-001, AC-008 | EF Core persisted state and migration history | Persisted Event and Registration state inspected using fresh contexts. Local restart and isolated backup restoration evidence established. | VERIFIED FOR LESSON SLICE | Production restart and redeployment persistence remain pending. |
| SRS §11, NFR-SEC-005, AC-009 | Controlled validation, authorization and business-rule responses; shared Error handler and view | Negative HTTP tests and controlled unexpected-error/SQL-outage checks passed. Neutral HTTP 500 response and correlation reference observed. | VERIFIED FOR LESSON SLICE | Expected refusals remain distinct from unexpected exceptions. |
| AC-010 | `tests/CampusEvents.Tests/` | Local and remote execution: 115 passed, 0 failed, 0 skipped. Capacity-sensitive and authorization-sensitive regression coverage retained. | VERIFIED FOR LESSON SLICE | CI failure-gate and restored execution also verified. |
| NFR-SEC-001 | Server-side role and ownership guards | Protected endpoint tests, direct unauthorized requests and persisted-state checks passed. | VERIFIED FOR LESSON SLICE | Navigation visibility does not replace server-side authorization. |
| NFR-SEC-002 | ASP.NET Core Identity password handling | Identity authentication regression tests and framework/configuration review completed. | VERIFIED FOR LESSON SLICE | Identity password handling retained; no plaintext password storage introduced. |
| NFR-SEC-003 | Antiforgery form and endpoint validation | Missing-token mutation requests and applicable authenticated HTTP regression tests passed. | VERIFIED FOR LESSON SLICE | Preserve antiforgery enforcement for state-changing forms. |
| NFR-SEC-004 | Development user secrets, ignored configuration and protected production settings | Local repository and configuration review identified no tracked sensitive credential values. | PARTIAL | Production secret storage, key custody and access controls require host verification. |
| NFR-PER-001 | Public browse and Details routes | Published local Release measured with 500 Events and 2,000 Registrations. See the [RTM timings](../RTM.md#performance-verification). | PARTIAL | Initial browse exceeded approximately two seconds. Approved production workload and environment verification remain pending. |
| NFR-PER-002 | Database-composed filtered and paginated public query | SQL and HTTP evidence established filtering before materialization, deterministic ordering and bounded pagination with 10/25/50 page sizes. | VERIFIED FOR LESSON SLICE | Public eligibility, title/location and Category filtering retained. |
| NFR-USA-001–NFR-USA-004 | Role navigation, validation feedback, operation feedback and confirmation forms | Local actor workflows and browser spot checks established usable navigation, controlled feedback and applicable confirmation actions. | VERIFIED FOR LESSON SLICE | Repeat applicable checks on the approved deployment. |
| NFR-ACC-001–NFR-ACC-003 | Semantic Razor labels, headings, focus styling and pagination controls | Keyboard navigation, visible focus, labeled controls, validation feedback and responsive layouts inspected. | VERIFIED FOR LESSON SLICE | Local spot-check evidence does not constitute formal accessibility certification. |
| NFR-REL-002, NFR-REL-003 | Validation and authorization guards, transactions and capacity constraints | Rejected changes preserved persisted state. Final-seat and forced-contention regression cases passed. | VERIFIED FOR LESSON SLICE | Capacity and lifecycle invariants preserved for tested interleavings. |
| NFR-COM-001, NFR-COM-002 | Responsive Razor pages and project-owned CSS | Edge and Brave tested at 375 and 1280 px across the recorded actor workflows. No browser console errors observed. | VERIFIED FOR LESSON SLICE | Both tested browsers use Chromium. Wider compatibility and deployed verification remain pending. |
| AC-011 | Combined security, usability, accessibility, reliability, compatibility and performance evidence | Local quality checks completed with the recorded outcomes. Performance and host-dependent security acceptance remain open. | PARTIAL | Do not represent local spot checks as complete production quality acceptance. |
| AC-012 | Release artifact, CI workflow and approved deployment | Local Release publication, successful CI packaging, downloaded ZIP integrity and failure-gate verification completed. | PARTIAL | Approved host, live URL, production migrations, CD and smoke verification remain pending for Lesson 10. |
| AC-013 | Root README.md, repository layout and setup instructions | Local prerequisites, build, testing and database setup paths documented and used during verification. | VERIFIED FOR LESSON SLICE | Local setup and test documentation. Live URL and deployment are tracked under AC-012. |

## Evidence context

December 4, 2026 (UTC−04), local Windows Release, isolated SQL Server LocalDB, Edge and Brave. See the [cumulative RTM](../RTM.md#lesson-09--hardening-regression-testing-and-release-engineering) for procedures, timings, test inventory and manual observations.

## Continuous Integration and Release evidence

GitHub Actions used `.github/workflows/cems-ci.yml` on Windows. The [RTM run record](../RTM.md#continuous-integration-verification) includes durations, the failure exit and gating behavior, and restoration provenance.

| Workflow run | Source revision / synthetic build revision | Tests passed / failed / skipped | Artifacts |
| --- | --- | --- | --- |
| [Initial success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47474540421), PR #1 | `d44b4f8df4f1793c4c2741662ecd15ae5efdeb80` / `1945b23392379534bd3ceb746dc62807a9f346cc` | 115 / 0 / 0 | `cems-test-results-47474540421`, `cems-release-1945b23392379534bd3ceb746dc62807a9f346cc`. Inner `cems-release.zip` SHA-256 `E52D9EA654F53F5DE0C9C74B57CBA1ABEEBF7B2FB0E8944FCCDB077FEF56D3FC`, matched by independent download and hashing with `certutil`. |
| [Intentional failure](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47476390411), PR #2 | `77836ec9aaea4f90e9339050106e7cf514d968b7` / — | 115 / 1 intentional / 0 | `cems-test-results-47476390411`. Release publication, packaging and upload skipped. Zero Release artifacts. |
| [Restored success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47477687069), PR #2 | `d490302e38e40dfc05c0f0febc8e90153122bec2` / `5be091b8ee28a67b974d08cb8ac195b10aa41d3f` | 115 / 0 / 0 | `cems-test-results-47477687069`, `cems-release-5be091b8ee28a67b974d08cb8ac195b10aa41d3f`. Inner ZIP SHA-256 `6A62D562FE6814869BDB0976DE53E925925876FD55CDCE8F402DCDF0D14F1A44`, from the CI log. |

[Preliminary success](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47476200873) preceded the intentional failure commit on the disposable branch.

Local publication produced `CampusEvents-Release.tar`, SHA-256 `500b4dc946967d627e75f12a6094aa653e05d0fd34b72957ad1c3fe47eb06740`, from the accepted Lesson 08 parent with the verified, then-uncommitted Lesson 09 working tree. See the [handoff record](Operations-SOP.md#7-release-handoff-record).

## Operational control records

| Control | Owner | Artifact or host evidence | Status | Next action |
| --- | --- | --- | --- | --- |
| OPS-ACCOUNT — abuse prevention and Identity policy | Application maintainer | HTTP 429, Retry-After, action/address separation, replenishment and preserved lockout settings | VERIFIED locally | Approve production request budgets and account policy. |
| OPS-HTTP-LOG — metadata-only request diagnostics | Application/host operator | GET, POST, 429 and 500 diagnostic evidence; sensitive request values excluded | VERIFIED locally | Approve host log sink, access and retention. |
| OPS-PRIV — SQL and privileged identity separation | Deployment/DB/security owner | Restricted database runtime probe allowed authorized read/update and refused CREATE TABLE | BLOCKED — HOST NOT SPECIFIED | Establish and verify separate production runtime and migration authorities. |
| OPS-SECRETS — secret, session and proxy protection | Host operator | Local cookie attributes, restart persistence and repository secret review | BLOCKED — HOST NOT SPECIFIED | Verify production TLS, protected settings, proxy trust and key custody. |
| OPS-DATA — data inventory and security events | Data/privacy owner | Roster access boundaries, trusted actor attribution and negative disclosure checks | BLOCKED — POLICY UNDECIDED | Approve production data retention and access policies. |
| OPS-SUPPLY — advisory and artifact audit | Release maintainer | NuGet direct/transitive advisory review, tested revisions and SHA-256 artifact evidence | VERIFIED locally | Repeat the applicable checks for deployment handoff. |
| OPS-RECOVERY — backup, SOP, runbook and playbook | DBA/operations/security owner | COPY_ONLY/CHECKSUM backup, RESTORE VERIFYONLY, isolated restore and incident rehearsal | VERIFIED locally; institutional policy pending | Approve recovery objectives, retention and response responsibilities. |

See [Production Readiness](Production-Readiness.md) for procedures, configuration, privilege and exposure boundaries.

## Release decision

At the Lesson 09 checkpoint, local and CI verification passed. Documentation-revision validation and PR #1 integration were pending. Production promotion was no-go pending the approved host, policy, authorities, live URL, migration, and smoke evidence in Lesson 10.

## Lesson 10 hosted acceptance

[Production application](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net) · [Full hosted requirements evidence](../RTM.md#lesson-10--cloud-deployment-devops-and-midterm-delivery) · [Hybrid release handoff](Operations-SOP.md#lesson-10-hybrid-deployment-handoff)

Azure for Students, `rg-cems`, Windows App Service `cems-jmt`, Azure SQL `cemsdb`. The first automatic production deployment used `87fbb88059d9ee4441c7fb3c930a6409de0a9265`. PR #5 subsequently deployed `64a927bc389d05265d995f6c3820e11d7916b0a8`. [Lesson 10 PR CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47594689188) · [Initial automatic deployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47595859447) · [Documentation redeployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322).

The table preserves the earlier Lesson 10 checkpoint. The [mandatory follow-up](#mandatory-follow-up-results) supersedes its populated keyboard and startup/key inspection gaps. See [consolidated final acceptance](../RTM.md#consolidated-final-acceptance) for current status.

| Requirement | Lesson 10 evidence | Status |
|---|---|---|
| UC-001 / AC-001 | Hosted details, filters and populated sizes 10/25/50 passed. Actual keyboard traversal of Next, Previous, Last and First showed 10+1 rows at size 10 and retained search, Category and page size. | PASS |
| UC-002–004 / AC-002/004–005 | Account flows, protected access, last seat, refusal paths, cancellation and refresh passed. | PASS |
| UC-005 / AC-003 | Owned management, ordinary and dual-role foreign refusals, and reachable owner refusals were verified on the host. Nonfuture and repeated publication, Draft and started/Cancelled cancellation, Cancelled edit/republish, Published/Cancelled deletion and capacity below two registrations were refused with unchanged data. | PASS for reachable hosted flows |
| UC-006 / AC-006 | Hosted owner roster and ordinary foreign Organizer refusal passed. A fresh dual-role session read the foreign roster with capacity 2, one current registration and one remaining place. Following Organizer removal, fresh Administrator-only access again returned 403 to the roster. | PASS |
| UC-007–008 / AC-007 | Administrator Category/role management, populated oversight paging and cancellation verified. | PASS |
| AC-008 | Refresh/fresh-session persistence and ordinary redeployment persistence observed. After PR #5, the protected fixture digest and Event 4 owner, status, registration count and capacity matched. Existing Administrator access remained available without fresh sign-in in the restored profile. | PASS |
| AC-010 | 115/115 LocalDB regressions, 13/13 local bootstrap checks and 115/115 in the Windows deployment CI job. | PASS |
| AC-011 | Two-browser, HTTPS, role boundaries, safe errors and responsive/focus sampling observed. Populated keyboard, approved workload and startup/key evidence remain open. | PARTIAL |
| AC-012 | Same-run checksum, OIDC, hosted deploy and live HTTPS smoke passed. Prescribed hosted acceptance remains incomplete. | PARTIAL |
| AC-013 | Exact live URL, existing setup, actual hybrid workflow and operational handoff documented. | PASS |

The downloaded inner Release ZIP matched SHA-256 `FC306545834AE075C58126F829A2FB6B67815EBEF11C7E59594B98C3B4C64112`. The [intentional CI failure](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47597219288) skipped Release packaging and upload. [Restored CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47598198106) passed.

Submission closeout includes outstanding approved-workload evidence and the remaining application-audit log coverage limitation. Hosted dual-role behavior and restoration, populated paging and keyboard operation, persistence and ticket continuity across redeployment, and read-only inspection of the Windows startup log and key directory are recorded. Keep the live URL available. Submit the public GitHub link and both reviewed-caption public or unlisted YouTube videos per the rubric.

### Mandatory follow-up results

- **PASS — isolated migration failure stop.** The real Category uniqueness migration exited 1, did not enter migration history and skipped the local downstream sentinel. The corrected positive control exited 0 and invoked the sentinel once.
- **PASS — pre-redeployment baseline.** Private Administrator access, Event 4 and its current registration count were recorded. [Protected comparison sequence](Recovery-and-Incident-Response.md#final-documentation-redeployment-baseline).
- **PASS — production migration, runtime authority, and firewall cleanup.** Operator evidence confirmed four EF Core 10.0.13 migrations, exactly two runtime roles with DML allowed and sampled DDL denied, and removal of temporary Query Editor access. The hosted catalog continued working with only the two App Service firewall rules. [Detailed operator evidence](Operations-SOP.md#verified-production-sql-and-firewall-evidence).
- **PARTIAL — earlier checkpoint.** No eligible catalog fixtures, hosted dual-role session or approved representative hosted workload were available at that checkpoint. The December 6 public paging result below closes the catalog gap. The hosted dual-role observation below closes the corresponding session gap. The Lesson 09 local measurements with 500 Events and 2,000 Registrations remain recorded alongside the [local performance follow-up](../RTM.md#representative-performance-follow-up).
- **PASS — cross-redeployment persistence and authentication continuity.** [PR #5 deployment](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47604992322) succeeded for `64a927bc389d05265d995f6c3820e11d7916b0a8`. The protected data digest matched and Administrator access survived the deployment and local browser reopening without a fresh sign-in. See the [pre/post comparison](Recovery-and-Incident-Response.md#pr-5-post-deployment-persistence).
- **PASS — December 6 populated public pagination and NFR-ACC-002 pager.** All 11 presentable Events were retained. Actual browser navigation and Tab, Shift+Tab and Enter checks passed. [Public demo fixtures](https://cems-jmt-emc5b0adgzerf4c2.spaincentral-01.azurewebsites.net/Events?search=Campus+Discovery+Week&categoryId=3&pageSize=10).
- **PASS — hosted UC-006 and the dual-role ownership boundary.** The original Administrator briefly held Organizer access under authorization. The foreign roster was readable, four foreign mutations were denied, and a fresh session after grant removal returned to Administrator only. [Hosted results](../RTM.md#december-6-hosted-dual-role-and-azure-inspection).
- **Observed — Azure logging and Data Protection.** The startup event-log sample and key-directory inspection passed within scope. Application audit delivery and key encryption-at-rest settings were not verified. [Inspection evidence](Production-Readiness.md#december-6-app-service-logging-and-key-storage).
- **PARTIAL — production application audit logging.** An authorized Information-level filesystem sample generated one catalog response and one controlled fictional login refusal, but all five SCM directory probes returned 404. The previous Error threshold and sampled logging flags were verified after restoration. [Diagnosis and capture evidence](Production-Readiness.md#production-application-audit-logging-diagnosis).
- **PASS — reachable hosted UC-005 owner-only refusals.** Fictional Events 35–37 established the applicable refusals and unchanged state. Both registrations were removed, Event 36 was Cancelled, Draft 37 was deleted, and the Organizer grant was removed. Event 35 remains Published after start under normal lifecycle rules. The 11 demonstration Events were retained. The pre-existing-registrations Draft guard remains isolated-only evidence.

### Final submission audit

| Professor material | Repository evidence |
|---|---|
| Lessons 01–03 | MVC catalog slice, EF migrations and SQL-backed public catalog, followed by search, Category filtering and bounded pagination. |
| Lessons 04–06 | Identity and role boundaries, Organizer forms and ownership, and protected Event lifecycle and validation. |
| Lessons 07–08 | Participant registration and capacity, rosters and Administrator oversight. |
| Lessons 09–10 | Automated regression and Release evidence, incident and operations guidance, protected CI/CD, hosted acceptance and deployment recovery evidence. |

The GitHub deliverables in the capstone rubric are present. The root README documents clone/setup, database, build, test and deployment and contains the working production URL. The root RTM preserves lesson evidence and the approved SRS v1.3.3 baseline. CR-005 is pending approval. The separate graded video deliverables are outside this repository publication audit.

The tracked and locally reachable Git history review found no production credentials, private key material, participant dataset, publish profile, database or generated build/release artifact. Sample identities and test-only credentials are fictional. Deployment authenticates to Azure through OIDC. [Required CI on main](https://github.com/jmulinellitorres/CampusEvents/branches) is `build-test-publish`. [PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged for final integration. [PR head CI](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47606788112) passed for `4ad62bf5bcba3ff1cd8f7e97909510654bdf71c4`. [Failure rehearsal PR #4](https://github.com/jmulinellitorres/CampusEvents/pull/4) closed without merge. Its failed run retained test evidence and skipped release packaging and upload.

Production application audit delivery is VERIFIED for the December 6 catalog and failed-login capture. NFR-PER-001 and AC-011 remain PARTIAL pending representative performance acceptance. AC-012 deployment and hosted demonstration evidence is verified, with instructor approval of the specific environment unconfirmed in the record. NFR-PER-002 has local SQL composition evidence. [Consolidated final acceptance](../RTM.md#consolidated-final-acceptance).

[Final PR #6](https://github.com/jmulinellitorres/CampusEvents/pull/6) merged documentation commit `831dc02` into production merge `277035f92c0b501160fc525d7e795e0a6b474082`. [Final PR CI 47611090457](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47611090457) and [automatic deployment 47612042023](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47612042023) succeeded. The pre-correction final regression baseline was 115 passed, 0 failed, 0 skipped.

[PR #7](https://github.com/jmulinellitorres/CampusEvents/pull/7) merged and [Azure deployment 47616859797](https://github.com/jmulinellitorres/CampusEvents/actions/runs/47616859797) succeeded for production revision `25fa2460567231184a2508a38a7115a0f8d0d183`. The successful production capture supersedes the earlier filesystem 404 and local-only evidence within the tested scope. [Production audit verification](Production-Readiness.md#december-6-production-application-audit-verification).
