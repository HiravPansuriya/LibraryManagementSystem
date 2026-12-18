# Skills — Reusable Implementation Playbooks for LMS

This file defines step-by-step playbooks ("skills") for common tasks in **LibraryManagementSystem**. Follow the matching playbook when adding features or fixing bugs.

---

## Skill 1: Add a New Backend API Feature / Endpoint
1. **Model & DbContext** *(if new entity/column is needed)*:
   - Add or update entity in `LibraryManagementSystem.API/Models/`.
   - Configure indexes, constraints, and relationships in `Data/LibraryDbContext.cs`.
   - Add an EF Core migration: `dotnet ef migrations add <MigrationName> --project LibraryManagementSystem.API`.
2. **DTOs**:
   - Create request/response/search DTOs under `DTOs/<Module>/`.
   - Add Data Annotations and `[NotWhiteSpace]` where appropriate.
3. **Service Contract & Implementation**:
   - Add method signature to `Interfaces/I<Module>Service.cs`.
   - Implement in `Services/<Module>Service.cs` using `AsNoTracking()` for read queries and transactions for multi-step writes.
   - Register any new service in `Program.cs` (`builder.Services.AddScoped<I..., ...>()`).
4. **Controller**:
   - Add endpoint in `Controllers/<Module>Controller.cs` with explicit `[Authorize(Roles = ...)]` or `[Authorize]` / `[AllowAnonymous]`.
   - Validate route IDs (`if (id <= 0) return BadRequest(new ApiErrorResponseDto ...)`).
5. **Tests**:
   - Add unit/integration tests in `LibraryManagementSystem.Tests/` using `TestDbContextScope.CreateAsync()`.

---

## Skill 2: Add a New Blazor Page & API Integration
1. **Frontend Models**:
   - Create DTO and form models in `LibraryManagementSystem.Web/Models/<Module>/`.
2. **API Service Wrapper**:
   - Add methods to the relevant `Services/*ApiService.cs` (or create a new one and register it in `LibraryManagementSystem.Web/Program.cs`) using `AuthenticatedApiClient`.
3. **Razor Page**:
   - Create `Components/Pages/<PageName>.razor` with `@page "/<route>"` and `<PageTitle>... - Athenaeum LMS</PageTitle>`.
   - Use `.lms-page-header`, `.card`, `.lms-item-card`, and `.lms-modal-backdrop` classes from `wwwroot/app.css`.
   - Wrap API calls in `try { ... } catch (ApiRequestException ex) { ... } catch (HttpRequestException) { ... }`.
4. **Routing & Navigation**:
   - Register the page name in `Components/Routes.razor` (`GetRequiredRoles` or `IsPublicPage`).
   - Add a `<NavLink>` with a Bootstrap Icon (`bi-*`) in `Components/Layout/NavMenu.razor`, respecting `IsCollapsed` and `<AuthorizeView Roles="...">`.

---

## Skill 3: Add Search, Filtering, Sorting, or Pagination
1. **Backend**:
   - Add filter/sort properties to `DTOs/<Module>/<Module>SearchDto.cs`.
   - Apply `.Where(...)` filters and `SortBy` switch ordering in `Services/<Module>Service.cs`.
2. **Frontend**:
   - Pass new query parameters in `Services/<Module>ApiService.cs` using `Uri.EscapeDataString(...)`.
   - Add filter/sort controls in the Razor page's filter card, reset `currentPage = 1` on filter apply/clear, and slice results via `Skip((currentPage - 1) * PageSize).Take(PageSize)`.

---

## Skill 4: Debug & Fix API/UI Errors Safely
1. **Check Status Codes & Exception Flow**:
   - Inspect `GlobalExceptionMiddleware.cs` to see how exceptions map to HTTP status codes.
   - Ensure `401` is only returned for authentication failures, never for form/business validation.
2. **Check Frontend Catch Order**:
   - Verify `ApiRequestException` is caught before `HttpRequestException` and `Exception` in `.razor` files.
3. **Verify Build & Tests**:
   - Run `dotnet build LibraryManagementSystem.API/LibraryManagementSystem.API.csproj`
   - Run `dotnet build LibraryManagementSystem.Web/LibraryManagementSystem.Web.csproj`
   - Run `dotnet test LibraryManagementSystem.Tests/LibraryManagementSystem.Tests.csproj`
