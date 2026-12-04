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
