# TickStack

A cloud-deployed Task Tracking REST API built with ASP.NET Core 8, Entity Framework Core, and SQL Server.

TickStack was created as a practical .NET backend and Azure cloud practice project, covering REST API development, database integration, cloud deployment, application monitoring, and CI/CD.

## Project Overview

TickStack provides RESTful APIs for managing tasks.

The application supports:

- Creating tasks
- Retrieving tasks
- Updating tasks
- Completing tasks
- Deleting tasks
- Managing task priority and status
- Tracking task due dates

The backend follows a layered architecture that separates API, application/business logic, domain models, and infrastructure/database concerns.

The application is deployed to Microsoft Azure using:

- **Azure App Service** – hosts the ASP.NET Core API
- **Azure SQL Database** – cloud database
- **Application Insights** – application monitoring and logging
- **GitHub Actions** – CI/CD automation

## Architecture

```text
                         GitHub
                            │
                         git push
                            │
                            ▼
                    GitHub Actions
                            │
                       CI/CD Pipeline
                            │
                            ▼
                  ┌──────────────────┐
                  │ Azure App Service│
                  │                  │
                  │   .NET 8 API     │
                  └────────┬─────────┘
                           │
                        EF Core
                           │
                           ▼
                  ┌──────────────────┐
                  │    Azure SQL     │
                  │   TickStackDb    │
                  └──────────────────┘

                    Application Insights
                           ▲
                           │
                        ILogger
                           │
                       .NET API

```
Architecture Flow
- 1.Code changes are pushed to the GitHub repository.
- 2.GitHub Actions automatically restores, builds, publishes, and deploys the API.
- 3.The ASP.NET Core API runs on Azure App Service.
- 4.Entity Framework Core communicates with Azure SQL Database.
- 5.Application logging is implemented using ILogger.
- 6.Application Insights collects application telemetry, traces, requests, and exceptions.

## Tech Stack

| Category | Technology |
|---|---|
| Language | C# |
| Framework | .NET 8 |
| API | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | SQL Server / Azure SQL |
| API Documentation | Swagger / OpenAPI |
| Logging | `ILogger<T>` |
| Cloud Hosting | Azure App Service |
| Cloud Database | Azure SQL Database |
| Monitoring | Application Insights |
| CI/CD | GitHub Actions |
| Deployment Authentication | OIDC / User-assigned Managed Identity |
| Source Control | Git / GitHub |


## Project Structure

```text
TickStack/
│
├── .github/
│   └── workflows/
│       └── main_tickstack.yml
│
├── backend/
│   ├── src/
│   │   └── TaskTracker.Api/
│   │       │
│   │       ├── TaskTracker.Api/
│   │       │   ├── Controllers/
│   │       │   ├── Properties/
│   │       │   ├── Program.cs
│   │       │   ├── appsettings.json
│   │       │   └── TaskTracker.Api.csproj
│   │       │
│   │       ├── TaskTracker.Application/
│   │       │   ├── DTOs/
│   │       │   ├── Interfaces/
│   │       │   ├── Services/
│   │       │   └── TaskTracker.Application.csproj
│   │       │
│   │       ├── TaskTracker.Domain/
│   │       │   ├── Entities/
│   │       │   ├── Enums/
│   │       │   └── TaskTracker.Domain.csproj
│   │       │
│   │       └── TaskTracker.Infrastructure/
│   │           ├── Migrations/
│   │           ├── Persistence/
│   │           │   └── Configurations/
│   │           ├── Repositories/
│   │           └── TaskTracker.Infrastructure.csproj
│   │
│   └── tests/
│       └── TaskTracker.Api.Tests/
│
├── .gitignore
└── README.md
```

## API Endpoints

```text
GET     /api/Tasks
GET     /api/Tasks/{id}
POST    /api/Tasks
PUT     /api/Tasks/{id}
DELETE  /api/Tasks/{id}
PATCH   /api/Tasks/{id}/complete]
```