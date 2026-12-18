# Athenaeum — Library Management System (LMS)

A full-stack **Library Management System** built with **ASP.NET Core Web API (.NET 10)**, **Blazor Interactive Server**, **Entity Framework Core**, and **SQL Server**.

It provides a role-secured platform for librarians (**Admin**) and readers (**Member**) to manage book catalogs, member directories, 14-day book borrowing/returns, analytics dashboards, and user profiles.

---

## Key Features

### 1. Book Catalog Management
- Create, view, edit, and delete books with Title, Author, ISBN (unique), Category, Description, Total Copies, and Available Copies.
- Search by title, author, ISBN, or category; filter by category and availability (`Available` / `Unavailable`).
- Sort by title, author, newest added, or most available copies, with paginated card-grid browsing.
- Safeguards prevent reducing `TotalCopies` below currently issued copies or deleting books with issue history.

### 2. Member Directory Management (Admin)
- Register, view, update, activate, and deactivate library members.
- Search by name or email, filter by active status and membership date range, and sort by name or join date with pagination.
- Self-registered users via `/register` are automatically linked to (or created as) an active `Member` record.

### 3. Book Issue & Return Management (Admin)
- Issue available books to active members with a standard **14-day** borrowing period inside `Serializable` database transactions.
- Process book returns and automatically restore `AvailableCopies`.
- Search and filter issues by book title, ISBN, member name/email, status (`Issued` / `Returned`), overdue status, issue date range, and due date range, with sorting and pagination.

### 4. Role-Based Dashboards
- **Admin Dashboard (`/dashboard`)**: Summary KPIs (total titles, total copies, available copies, active members, currently issued, overdue books), category distribution donut chart, issue statistics bars, 12-month membership registration chart, and recent activities.
- **Member Dashboard (`/dashboard`)**: Personal borrowing summary, active/overdue/returned counts, and full personal borrowing history.

### 5. Authentication, Authorization & Profile Management
- JWT Bearer authentication with ASP.NET Core `IPasswordHasher<ApplicationUser>` and `Admin` / `Member` roles.
- Initial `Admin` account seeded at startup via `AdminSeeder` (`InitialAdmin` configuration).
- Self-service **My Profile (`/profile`)** page to update personal details (`FullName`, `PhoneNumber`, `Address`) and change password.

### 6. Validation, Error Handling & API Documentation
- Centralized `GlobalExceptionMiddleware` and custom `InvalidModelStateResponseFactory` returning standardized `ApiErrorResponseDto` payloads.
- Interactive **Swagger / OpenAPI** documentation with JWT Bearer authorization support.

---

## Solution Structure

```text
LibraryManagementSystem/
├── LibraryManagementSystem.slnx
├── LibraryManagementSystem.API/     # ASP.NET Core Web API, EF Core, Services, JWT Auth
├── LibraryManagementSystem.Web/     # Blazor Interactive Server Frontend (Athenaeum UI)
└── LibraryManagementSystem.Tests/   # xUnit Automated Test Suite (SQLite in-memory)
```

---

## Technologies Used

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application & API framework |
| ASP.NET Core Web API | RESTful backend services |
| Blazor Interactive Server | Responsive frontend UI |
| Entity Framework Core | ORM, migrations, and data access |
| SQL Server | Relational database |
| JWT Bearer | Stateless authentication & role authorization |
| Swashbuckle (Swagger) | Interactive API documentation |
| xUnit + EF Core SQLite | Automated unit and integration tests |

---

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server & SQL Server Management Studio (SSMS)
- Visual Studio 2026 (or VS Code / JetBrains Rider)

### 1. Clone the Repository
```bash
git clone https://github.com/HiravPansuriya/LibraryManagementSystem.git
cd LibraryManagementSystem
```

### 2. Configure API Settings
In `LibraryManagementSystem.API` (via `appsettings.Development.json` or User Secrets), configure:
- **`ConnectionStrings:LibraryDb`**: Your SQL Server connection string.
- **`Jwt`**: `Key` (at least 32 characters), `Issuer`, `Audience`, and `ExpirationMinutes`.
- **`InitialAdmin`**: `FullName`, `Email`, and `Password` (at least 12 characters) for the seeded Admin account.

### 3. Apply Database Migrations
```bash
dotnet ef database update --project LibraryManagementSystem.API
```

### 4. Run the Solution
Start both `LibraryManagementSystem.API` and `LibraryManagementSystem.Web` (e.g., via Visual Studio multiple startup projects or separate terminals):
```bash
dotnet run --project LibraryManagementSystem.API
dotnet run --project LibraryManagementSystem.Web
```

- **Swagger UI** (Development): `https://localhost:7259/swagger`
- **Blazor Web App**: `https://localhost:7188`

---

## API Endpoints Overview

| Module | Endpoints | Access |
|---|---|---|
| **Auth** | `POST /api/auth/register`, `POST /api/auth/login` | Public |
| **Profile** | `GET /api/auth/profile`, `PUT /api/auth/profile`, `POST /api/auth/change-password` | Authenticated |
| **Books** | `GET /api/books`, `GET /api/books/{id}` | Authenticated |
| **Books (Write)** | `POST /api/books`, `PUT /api/books/{id}`, `DELETE /api/books/{id}` | Admin |
| **Members** | `GET /api/members`, `GET /api/members/{id}`, `POST /api/members`, `PUT /api/members/{id}`, `PATCH /api/members/{id}/activate`, `PATCH /api/members/{id}/deactivate` | Admin |
| **Book Issues** | `GET /api/bookissues`, `GET /api/bookissues/{id}`, `POST /api/bookissues`, `POST /api/bookissues/{id}/return` | Admin |
| **Dashboard** | `GET /api/dashboard/summary`, `GET /api/dashboard/analytics`, `GET /api/dashboard/recent-activities` | Admin |
| **Member Dashboard** | `GET /api/dashboard/member` | Member |
| **Health** | `GET /api/health` | Public |

---

## Testing

Run the automated test suite (`LibraryManagementSystem.Tests`):
```bash
dotnet test LibraryManagementSystem.Tests/LibraryManagementSystem.Tests.csproj
```

---

## Project & AI Agent Documentation

- [`architecture.md`](architecture.md) — Solution architecture, database schema, auth flow, and frontend design system.
- [`rules.md`](rules.md) — Coding standards, validation/error-handling rules, and UI/testing conventions.
- [`skills.md`](skills.md) — Step-by-step playbooks for adding API endpoints, Blazor pages, filters, and debugging.
- [`agent.md`](agent.md) — Entry-point guide and workflow checklist for AI agents working on this repository.

---

## Author

**Hirav Pansuriya**  
GitHub: https://github.com/HiravPansuriya
