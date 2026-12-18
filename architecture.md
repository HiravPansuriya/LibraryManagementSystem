# Architecture — Athenaeum Library Management System (LMS)

This document describes the system architecture, project structure, data model, authentication flow, and UI design system of **LibraryManagementSystem** so AI agents and developers can extend it safely without breaking existing conventions.

---

## 1. Solution Overview

The solution (`LibraryManagementSystem.slnx`) is a **.NET 10** full-stack application split into three projects:

| Project | Role | Key Technologies |
|---|---|---|
| `LibraryManagementSystem.API` | RESTful backend, business logic, EF Core persistence, JWT auth | ASP.NET Core Web API, EF Core (SQL Server), Swashbuckle, `JwtBearer` |
| `LibraryManagementSystem.Web` | Frontend web portal | Blazor Interactive Server, `HttpClientFactory`, Bootstrap 5 + Bootstrap Icons |
| `LibraryManagementSystem.Tests` | Automated unit & integration tests | xUnit, EF Core SQLite (`DataSource=:memory:`) |

---

## 2. Backend Architecture (`LibraryManagementSystem.API`)

The API follows a **Controller → Service Interface → Service → `LibraryDbContext`** layered architecture.

### Directory Layout
- `Configuration/`: Strongly typed options (`JwtSettings`).
- `Constants/`: Role constants (`UserRoles.Admin`, `UserRoles.Member`).
- `Controllers/`: Thin HTTP endpoints (`AuthController`, `BooksController`, `MembersController`, `BookIssuesController`, `DashboardController`, `HealthController`).
- `Data/`: `LibraryDbContext`, `AdminSeeder` (seeds initial Admin from `InitialAdmin` config at startup), and EF Core `Migrations/`.
- `DTOs/`: Request, response, search/filter, and common error DTOs (`ApiErrorResponseDto`), organized by module (`Auth/`, `Books/`, `Members/`, `BookIssues/`, `Dashboard/`, `Common/`).
- `Interfaces/`: Service contracts (`IAuthService`, `IBookService`, `IMemberService`, `IBookIssueService`, `IDashboardService`).
- `Middleware/`: `GlobalExceptionMiddleware` for centralized exception-to-HTTP-status mapping.
- `Models/`: Domain entities (`ApplicationUser`, `Book`, `Member`, `BookIssue`) and `Enums/BookIssueStatus`.
- `Services/`: Business logic implementations (`AuthService`, `BookService`, `MemberService`, `BookIssueService`, `DashboardService`).
- `Validation/`: Custom data annotations (`NotWhiteSpaceAttribute`).

### Database Schema & Constraints (`LibraryDbContext`)
1. **`Books`**:
   - Unique index on `ISBN`.
   - Check constraint `CK_Books_CopyCounts`: `[TotalCopies] >= 0 AND [AvailableCopies] >= 0 AND [AvailableCopies] <= [TotalCopies]`.
2. **`Members`**:
   - Unique index on `Email` (stored trimmed and lowercased).
3. **`BookIssues`**:
   - `Status` stored as string (`MaxLength(20)` via `BookIssueStatus` enum: `Issued`, `Returned`).
   - Foreign keys to `Book` and `Member` configured with `DeleteBehavior.Restrict`.
   - Standard borrowing period: `14` days (`BorrowingPeriodDays = 14` in `BookIssueService`).
   - Issue and return operations execute inside `IsolationLevel.Serializable` transactions.
4. **`Users` (`ApplicationUser`)**:
   - Unique index on `NormalizedEmail` (uppercase invariant).
   - Stores `PasswordHash` via `IPasswordHasher<ApplicationUser>`.

### Authentication & Error Handling Pipeline
- **JWT Auth**: Configured in `Program.cs` using `JwtSettings` (`Key` >= 32 bytes, `Issuer`, `Audience`, `ExpirationMinutes`).
- **Auto-Link on Registration**: `AuthService.RegisterAsync` creates an `ApplicationUser` (`Role = Member`) **and** ensures a matching `Member` record exists for that email inside a transaction, so `/dashboard` (`MemberDashboard`) works immediately.
- **Validation**: `InvalidModelStateResponseFactory` returns `400 Bad Request` with `ApiErrorResponseDto`.
- **Exception Mapping (`GlobalExceptionMiddleware`)**:
  - `KeyNotFoundException` → `404 Not Found`
  - `InvalidOperationException` → `409 Conflict`
  - `UnauthorizedAccessException` → `401 Unauthorized`
  - `ArgumentException` → `400 Bad Request`
  - Unhandled exceptions → `500 Internal Server Error`
  - *Note:* Expected business-rule rejections on authenticated endpoints (such as `TryDeleteBookAsync` returning `409` or wrong current password throwing `ArgumentException` → `400`) avoid returning `401` or throwing unhandled exceptions unnecessarily.

---

## 3. Frontend Architecture (`LibraryManagementSystem.Web`)

The frontend is a **Blazor Interactive Server** app communicating with `LibraryManagementSystem.API` via named `HttpClient` `"LibraryApi"` (`https://localhost:7259/`).

### Directory Layout
- `Components/App.razor`: Loads Google Fonts (`Fraunces` + `Plus Jakarta Sans`), Bootstrap 5, Bootstrap Icons (`1.11.3`), and `app.css`.
- `Components/Routes.razor`: Central `<Router>` with `<AuthorizeView>` role gating (`IsPublicPage`: `Home`, `Login`, `Register`; `GetRequiredRoles`: `Admin,Member` for `Dashboard`, `Books`, `Profile`; `Admin` for `Members`, `BookIssues`).
- `Components/Layout/`:
  - `MainLayout.razor` & `MainLayout.razor.css`: Sticky glassmorphic topbar + auth-gated collapsible sidebar (`264px` expanded / `78px` icon-only collapsed on desktop; slide-over drawer on mobile).
  - `NavMenu.razor`: Role-aware navigation links with Bootstrap Icons and minimize toggle.
- `Components/Pages/`:
  - Public: `Home.razor`, `Login.razor`, `Register.razor`, `NotFound.razor`, `Error.razor`.
  - Authenticated: `Dashboard.razor` (renders Admin view or `<MemberDashboard />`), `MemberDashboard.razor`, `Books.razor`, `Members.razor`, `BookIssues.razor`, `Profile.razor`.
- `Models/`: Frontend DTOs and `EditForm` models organized by module (`Auth/`, `Books/`, `Members/`, `BookIssues/`, `Dashboard/`).
- `Services/`:
  - `TokenStore`: Reads/writes JWT in browser `localStorage` (`library_auth_token`), handling prerendering & disconnected circuits safely.
  - `CustomAuthenticationStateProvider`: Parses JWT claims and maps standard/WS-Fed claim types to `ClaimTypes.*`.
  - `AuthenticatedApiClient`: Attaches `Bearer` token, parses `ApiErrorResponseDto` / `ProblemDetails` into `ApiRequestException`, and clears the session only on `401 Unauthorized`.
  - Typed API wrappers: `AuthApiService`, `BookApiService`, `MemberApiService`, `BookIssueApiService`, `DashboardApiService`.
- `wwwroot/app.css`: Athenaeum design tokens (`--lms-bg: #f7f5f0`, `--lms-sidebar-bg: #0f1f26`, `--lms-primary: #0d6e5b`, `--lms-accent: #d97706`), card grids (`.lms-item-card`), and confirmation modals (`.lms-modal-backdrop`, `.lms-modal-card`).

---

## 4. Test Architecture (`LibraryManagementSystem.Tests`)

- Uses `TestDbContextScope` to spin up an isolated in-memory **SQLite** database (`DataSource=:memory:`) per test so EF Core relational transactions (`BeginTransactionAsync`) and constraints behave realistically without requiring SQL Server.
- Covers `AuthServiceTests`, `BookServiceTests`, and `BookIssueServiceTests`.
