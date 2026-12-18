# Agent Guide — Working on LibraryManagementSystem

This file is the entry point for any AI coding agent working in `d:\Projects\Library_Management_System\LibraryManagementSystem`. Read this together with [architecture.md](architecture.md), [rules.md](rules.md), and [skills.md](skills.md) before making changes.

---

## 1. Context & Orientation
- **Solution File**: `LibraryManagementSystem.slnx`
- **Backend**: `LibraryManagementSystem.API/` (ASP.NET Core Web API, `.NET 10`, EF Core + SQL Server, Swagger at `/swagger`)
- **Frontend**: `LibraryManagementSystem.Web/` (Blazor Interactive Server, `.NET 10`, connects to API at `https://localhost:7259/`)
- **Tests**: `LibraryManagementSystem.Tests/` (xUnit + EF Core SQLite in-memory)

---

## 2. Mandatory Pre-Edit Checklist
Before editing code, verify:
1. Which layer(s) the task touches (`API`, `Web`, `Tests`, or all three).
2. Whether any role-based access control (`UserRoles.Admin` / `UserRoles.Member` in API, `Routes.razor` + `NavMenu.razor` in Web) is affected.
3. Whether `Member` and `ApplicationUser` email synchronization or `Book.AvailableCopies` invariants (`CK_Books_CopyCounts`) are impacted.

---

## 3. Agent Workflow
1. **Locate & Read**: Inspect only the relevant Controller, Service, DTO, Service Wrapper, and Razor Page before editing.
2. **Implement Incrementally**:
   - Backend first: Model/Migration (if needed) → DTO → Interface → Service → Controller.
   - Frontend second: Model → `*ApiService` → `.razor` Page → `Routes.razor` / `NavMenu.razor`.
   - Tests third: Add or update xUnit tests in `LibraryManagementSystem.Tests/`.
3. **Preserve Existing Behavior**:
   - Do not break existing API response shapes or existing routes (`/`, `/login`, `/register`, `/dashboard`, `/books`, `/members`, `/book-issues`, `/profile`).
   - Keep `ApiRequestException` handling intact in all Blazor pages.
4. **Verify**:
   - Build `LibraryManagementSystem.API` and `LibraryManagementSystem.Web` with 0 errors.
   - Run `dotnet test LibraryManagementSystem.Tests/LibraryManagementSystem.Tests.csproj` and confirm all tests pass.
   - Note: If `LibraryManagementSystem.Web.exe` or `LibraryManagementSystem.API.exe` is currently running in Visual Studio, its output binary may be locked during `dotnet build`.

---

## 4. Planned / Future Extension Ideas
If asked to expand the LMS further, these features fit cleanly into the existing architecture:
- **Borrowing Limits & Duplicate-Issue Guard** in `BookIssueService.IssueBookAsync` (max active loans per member, block duplicate active issue of the same book, optional overdue block).
- **Late Fine Calculation** on `BookIssue` (`FineAmount`, `IsFinePaid`, configurable daily rate in `appsettings.json`).
- **Book Renewal** (`POST /api/bookissues/{id}/renew` to extend `DueDateUtc`).
- **Book Reservations / Borrow Requests** for `Member` users on `Books.razor` when `AvailableCopies == 0`.
