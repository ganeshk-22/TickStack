# TickStack

TickStack is a task-tracking REST API built with ASP.NET Core 8, Entity Framework Core, and SQL Server. Users register or log in to receive a JWT, then use that token to manage their own tasks.

## Features

- User registration and login
- JWT-protected task endpoints
- Tasks scoped to the authenticated user
- Create, list, view, update, complete, and delete tasks
- SQL Server persistence through Entity Framework Core
- Swagger UI for API exploration


## Request flow

1. A user registers or logs in through `/api/auth`.
2. The API returns a JWT containing the user's ID.
3. The client sends that token as a bearer token when calling task endpoints.
4. The API reads the user ID from the token.
5. The task service and repository use that ID to restrict task access to the authenticated user.

## Technology

| Area | Technology |
|---|---|
| Runtime | .NET 8 |
| API | ASP.NET Core Web API |
| Authentication | JWT bearer tokens |
| Data access | Entity Framework Core |
| Database | SQL Server / Azure SQL |
| API documentation | Swagger / OpenAPI |
| CI/CD | GitHub Actions |
| Hosting | Azure App Service |

## Project structure

```text
TickStack/
├── .github/workflows/                 # API build and deployment workflow
├── backend/
│   ├── src/TaskTracker.Api/
│   │   ├── TaskTracker.Api/            # Controllers, middleware, startup
│   │   ├── TaskTracker.Application/    # Services, DTOs, interfaces
│   │   ├── TaskTracker.Domain/         # Entities and enums
│   │   └── TaskTracker.Infrastructure/ # EF Core, migrations, repositories
│   └── tests/TaskTracker.Api.Tests/    # Test project
```

## Run locally

Requirements: .NET 8 SDK and a reachable SQL Server database.

From the repository root, configure local secrets in PowerShell:

```powershell
cd backend\src\TaskTracker.Api\TaskTracker.Api

dotnet user-secrets set "Jwt:Key" "<random-secret-at-least-32-characters>"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>"
```

Do not commit JWT signing keys, passwords, or machine-specific connection strings. 

- `Jwt__Key`
- `ConnectionStrings__DefaultConnection`

Apply EF Core migrations from the repository root:

```powershell
dotnet ef database update `
  --project backend\src\TaskTracker.Api\TaskTracker.Infrastructure\TaskTracker.Infrastructure.csproj `
  --startup-project backend\src\TaskTracker.Api\TaskTracker.Api\TaskTracker.Api.csproj
```

Run the API:

```powershell
cd backend\src\TaskTracker.Api\TaskTracker.Api
dotnet run --launch-profile https
```

Open Swagger at [https://localhost:7079/swagger](https://localhost:7079/swagger). If that port is unavailable, use the URL printed when the API starts.

## Authentication in Swagger

1. Call `POST /api/auth/register` with an email, display name, and password, or log in using `POST /api/auth/login`.
2. Copy the `token` value from the response.
3. Click **Authorize** in Swagger and paste the token. The Swagger bearer scheme adds the `Bearer` prefix.
4. Call the task endpoints while authorized.

Registration and login are public. Task endpoints require a valid token.

### Register request

```json
{
  "email": "user@example.com",
  "displayName": "Example User",
  "password": "a-strong-password"
}
```

### Login request

```json
{
  "email": "user@example.com",
  "password": "a-strong-password"
}
```

## Task endpoints

All task endpoints require a bearer token. A user can only access tasks belonging to their account.

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/Tasks` | List the authenticated user's tasks |
| `POST` | `/api/Tasks` | Create a task |
| `PUT` | `/api/Tasks/{id}` | Update a task |
| `PATCH` | `/api/Tasks/{id}/complete` | Mark a task complete |
| `DELETE` | `/api/Tasks/{id}` | Delete a task |

### Create task request

```json
{
  "title": "Prepare project release",
  "description": "Review the release checklist",
  "priority": 2,
  "dueDate": "2026-12-20T12:00:00Z"
}
```

Priority values: `1` = Low, `2` = Medium, `3` = High.

### Update task request

```json
{
  "title": "Prepare project release",
  "description": "Finish the release checklist",
  "status": 2,
  "priority": 3,
  "dueDate": "2026-12-20T12:00:00Z"
}
```

Status values: `1` = Pending, `2` = In Progress, `3` = Completed. Use `null` for an optional description or due date.

The task API returns `404 Not Found` when a task does not exist or does not belong to the authenticated user.

## Build and tests

Build the API:

```powershell
dotnet build backend\src\TaskTracker.Api\TaskTracker.Api\TaskTracker.Api.csproj
```

Run the test project:

```powershell
dotnet test backend\tests\TaskTracker.Api.Tests\TaskTracker.Api.Tests.csproj
```

The test project exists; add and run meaningful tests as authentication and task behavior evolve.

## Local files and secrets

Keep local credentials and emulator data out of Git:

- Use .NET User Secrets locally for API keys and connection strings.
- Keep source files, project files, migrations, and shared configuration templates in Git.