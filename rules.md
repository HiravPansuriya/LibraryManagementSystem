# Project Rules & Coding Standards — Library Management System

Follow these rules whenever modifying or extending `LibraryManagementSystem.API`, `LibraryManagementSystem.Web`, or `LibraryManagementSystem.Tests`.

---

## 1. General & Architectural Rules
1. **Preserve Layer Separation**:
   - Controllers in `LibraryManagementSystem.API/Controllers/` must stay thin—delegate all business logic and database queries to service interfaces in `Interfaces/` implemented in `Services/`.
   - Never inject `LibraryDbContext` directly into controllers (except `HealthController` for `CanConnectAsync()`).
2. **Never Leak Entities**:
   - Always map database entities (`Book`, `Member`, `BookIssue`, `ApplicationUser`) to DTOs in `DTOs/` before returning from API endpoints.
3. **Keep `Admin` and `Member` Roles Strictly Enforced**:
   - Use `UserRoles.Admin` and `UserRoles.Member` constants on the backend.
   - Mirror role restrictions in both `Routes.razor` (`GetRequiredRoles`) and `NavMenu.razor` (`<AuthorizeView Roles="...">`) on the frontend.
4. **Do Not Hardcode Secrets**:
   - Keep `ConnectionStrings:LibraryDb`, `Jwt:Key`, and `InitialAdmin` credentials in `appsettings.Development.json` / User Secrets / environment variables—never commit secrets to `appsettings.json` or source files.

---

## 2. Backend (`LibraryManagementSystem.API`) Rules
1. **Validation & Error Responses**:
   - Use Data Annotations + `[NotWhiteSpace]` on all incoming DTOs.
   - Return standardized `ApiErrorResponseDto` payloads on `400`, `404`, and `409` responses.
   - **Important (`401` vs `400`/`409`)**: Never return `401 Unauthorized` for business-rule or validation failures on already-authenticated endpoints (e.g., wrong current password on `change-password`). `AuthenticatedApiClient` treats `401` as an expired JWT and logs the user out. Use `ArgumentException` (`400`) or `InvalidOperationException` / `Conflict(...)` (`409`).
   - Prefer non-throwing result tuples (like `TryDeleteBookAsync`) for expected conflict checks in controllers so Visual Studio's debugger does not break on expected user actions.
2. **Transactions & Concurrency**:
   - Any operation that modifies inventory or creates linked records (e.g., `BookIssueService.IssueBookAsync`, `BookIssueService.ReturnBookAsync`, `AuthService.RegisterAsync`) must use a database transaction.
   - Guard relational-only transaction calls with `_context.Database.IsRelational()` if a service may run against non-relational providers.
   - Always preserve `CK_Books_CopyCounts` (`0 <= AvailableCopies <= TotalCopies`).
3. **Email & ISBN Normalization**:
   - `ApplicationUser.NormalizedEmail` uses `.Trim().ToUpperInvariant()`.
   - `Member.Email` uses `.Trim().ToLowerInvariant()`.
   - `Book.ISBN` uses `.Trim()`.
   - `DashboardService.GetMemberDashboardAsync` matches `Member` by case-insensitive email—keep `ApplicationUser.Email` and `Member.Email` synchronized.
4. **Database Schema Changes**:
   - Any change to `Models/` or `LibraryDbContext` requires creating a new EF Core migration (`dotnet ef migrations add <Name> --project LibraryManagementSystem.API`) and verifying `LibraryDbContextModelSnapshot.cs`.

---

## 3. Frontend (`LibraryManagementSystem.Web`) Rules
1. **API Communication & Error Handling**:
   - All authenticated API calls must go through `AuthenticatedApiClient` (never raw `HttpClient` without `TokenStore`).
   - In Razor pages, **always catch `ApiRequestException` before `HttpRequestException` and `Exception`** so exact API validation/conflict messages appear in the UI alert banner instead of generic fallback text.
2. **Authentication & Prerendering Safety**:
   - Remember Blazor Interactive Server prerenders before JS interop is available. `TokenStore` handles `InvalidOperationException` and `JSDisconnectedException`—do not call JS interop in `OnInitializedAsync` without guarding.
   - Keep `Routes.razor` (`IsPublicPage`, `GetRequiredRoles`) updated whenever adding a new `@page`.
3. **UI & Design System Consistency**:
   - Follow the **Athenaeum** design tokens in `wwwroot/app.css` (`--lms-bg`, `--lms-surface`, `--lms-primary`, `--lms-accent`, `--lms-border`, `--lms-font-serif`, `--lms-font-sans`).
   - Use **card grids** (`.lms-item-card`) and **centered confirmation modals** (`.lms-modal-backdrop` / `.lms-modal-card`) rather than inline table confirmations for destructive or state-changing actions.
   - Keep the sidebar hidden (`<AuthorizeView><Authorized>`) on unauthenticated pages (`Home`, `Login`, `Register`) and ensure all sidebar items support both expanded and icon-only collapsed modes (`IsCollapsed`).

---

## 4. Testing Rules (`LibraryManagementSystem.Tests`)
1. **Test Every New Service Method or Business Rule**:
   - Use `TestDbContextScope.CreateAsync()` (SQLite in-memory) for tests involving `LibraryDbContext` and transactions.
   - Keep the `Microsoft.EntityFrameworkCore.Sqlite` package version aligned with `LibraryManagementSystem.API`'s EF Core version (`10.0.15`) to avoid `CS1705` assembly version conflicts.
2. **Verify Before Finishing**:
   - Run `dotnet build` on both `API` and `Web` (with `0` errors) and `dotnet test LibraryManagementSystem.Tests/LibraryManagementSystem.Tests.csproj` (all tests passing) after every change.
