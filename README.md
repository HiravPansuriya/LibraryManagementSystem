# Library Management System

A full-stack Library Management System built using **ASP.NET Core Web API, Blazor, Entity Framework Core, and SQL Server**.

This project provides a centralized platform to manage books, library members, book issues, returns, and dashboard statistics. It includes JWT-based authentication, role-based authorization, API documentation, and validation/error handling.

## Features

### 1. Book Management
- Add new books.
- View all books and individual book details.
- Update book information.
- Delete books.
- Search books by title, author, ISBN, and category.
- Filter books.

### 2. Member Management
- Register and manage library members.
- View member information.
- Update and delete member records.
- Search members by name and email.

### 3. Book Issue Management
- Issue books to library members.
- Manage book issue records.
- Process book returns.
- Search book issues by book title.

### 4. Dashboard
- View library statistics.
- Monitor book and member information.
- View book issue-related statistics.

### 5. Authentication and Authorization
- User registration and login.
- JWT-based authentication.
- Role-based authorization.
- Protected API endpoints.

### 6. Validation and Exception Handling
- Input validation.
- Model validation.
- Global exception handling.
- Standardized API error responses.
- Frontend error handling.

### 7. API Documentation
- Swagger/OpenAPI integration.
- Interactive API documentation.
- JWT authentication support in Swagger UI.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | REST API development |
| Blazor | Frontend development |
| Entity Framework Core | ORM and database operations |
| SQL Server | Relational database |
| JWT | Authentication |
| Swagger / OpenAPI | API documentation |
| Postman | API testing |
| Git and GitHub | Version control |

## Project Structure

The solution contains two main applications:

- **LibraryManagementSystem.API** — Backend API, business logic, authentication, and database operations.
- **LibraryManagementSystem.Web** — Blazor frontend application.

## Prerequisites

Install the following software before running the project:

- Visual Studio 2026
- .NET 10 SDK
- SQL Server
- SQL Server Management Studio (SSMS)
- Postman (optional, for API testing)
- Git

## Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/HiravPansuriya/LibraryManagementSystem.git
```

### 2. Open the Solution

Open `LibraryManagementSystem.sln` in Visual Studio.

### 3. Configure the Database

Configure the SQL Server connection string in the API project's configuration.

Example:

```json
{
  "ConnectionStrings": {
    "LibraryDb": "YOUR_SQL_SERVER_CONNECTION_STRING"
  }
}
```

Replace the example with your actual SQL Server connection details.

### 4. Configure JWT Settings

Configure the JWT settings required by the API:

- Signing key
- Issuer
- Audience
- Token expiration

Keep secrets out of source control. Use User Secrets or environment variables for sensitive configuration.

### 5. Restore Dependencies

Run:

```bash
dotnet restore
```

### 6. Build the Solution

```bash
dotnet build
```

### 7. Run the Applications

Start the API and Blazor Web projects using Visual Studio's startup project configuration.

Make sure the API URL and frontend API configuration match.

## API Documentation

After starting the API application in Development mode, open:

```text
https://localhost:YOUR_API_PORT/swagger
```

Swagger provides interactive documentation for exploring and testing API endpoints.

## API Modules

- Authentication
- Books
- Members
- Book Issues
- Dashboard

## Testing

The project has been tested through:

- Swagger UI
- Postman
- Frontend and backend integration testing
- Authentication and authorization testing
- Validation and exception handling testing

## Future Improvements

- Automated unit and integration test suites.
- Advanced reporting and analytics.
- Fine-grained audit logging.
- Deployment to a cloud platform.

## Author

**Hirav Pansuriya**

GitHub: https://github.com/HiravPansuriya

---

*Library Management System — A full-stack application developed to manage library operations efficiently.*