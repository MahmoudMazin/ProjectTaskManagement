# Requirements traceability

This document maps the original specification to concrete types, endpoints, and files in this solution. Use it for reviews, onboarding, and audits.

## Stack and architecture

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| .NET 9, ASP.NET Core Web API | `net9.0` Web SDK project | `src/Api/ProjectTaskManagement.Api.csproj` |
| Entity Framework Core + SQL Server | EF Core + `UseSqlServer` | `src/Infrastructure/DependencyInjection.cs`, `src/Infrastructure/Persistence/ApplicationDbContext.cs` |
| Clean Architecture (Api / Application / Domain / Infrastructure) | Layer projects + references | `src/Api`, `src/Application`, `src/Domain`, `src/Infrastructure` |
| SOLID / separation of concerns | Interfaces in Application; implementations in Infrastructure; thin controllers | `src/Application/Common/Interfaces`, `src/Infrastructure`, `src/Api/Controllers` |
| Dependency Injection | Extension methods | `src/Application/DependencyInjection.cs`, `src/Infrastructure/DependencyInjection.cs`, `src/Api/Extensions/ServiceCollectionExtensions.cs` |
| Repository Pattern + Generic Repository | `IGenericRepository<T>`, `GenericRepository<T>` | `src/Application/Common/Interfaces/IGenericRepository.cs`, `src/Infrastructure/Persistence/Repositories/GenericRepository.cs` |
| Unit of Work | `IUnitOfWork`, `UnitOfWork` | `src/Application/Common/Interfaces/IUnitOfWork.cs`, `src/Infrastructure/Persistence/Repositories/UnitOfWork.cs` |
| DTO pattern | Request contracts in Api; feature DTOs in Application | `src/Api/Contracts`, `src/Application/Features/**/DTOs` |
| Global exception handling | Middleware maps domain/app exceptions to HTTP + `ApiResponse` | `src/Api/Middleware/ExceptionHandlingMiddleware.cs` |
| FluentValidation | Validators + MediatR pipeline | `src/Application/Features/**/*Validator.cs`, `src/Application/Common/Behaviors/ValidationBehavior.cs`, `src/Application/DependencyInjection.cs` |
| AutoMapper | Profiles | `src/Application/Common/Mappings/*.cs` |
| Swagger + JWT | Security scheme + versioned docs | `src/Api/Extensions/ConfigureSwaggerOptions.cs`, `src/Api/Extensions/WebApplicationExtensions.cs` |
| Result pattern + generic API wrapper | `Result` / `Result<T>`, `ApiResponse` / `ApiResponse<T>` | `src/Application/Common/Models/Result.cs`, `src/Application/Common/Models/ApiResponse.cs`, `src/Api/Controllers/ApiControllerBase.cs` |

---

## Authentication

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| Register API | `POST .../auth/register` | `src/Api/Controllers/AuthController.cs`, `src/Application/Features/Auth/Commands/Register/*` |
| Login API | `POST .../auth/login` | `src/Api/Controllers/AuthController.cs`, `src/Application/Features/Auth/Commands/Login/*` |
| JWT generation | HS256, claims (`sub`, email, name) | `src/Infrastructure/Services/JwtTokenService.cs`, `src/Infrastructure/Settings/JwtSettings.cs`, `src/Api/Extensions/ServiceCollectionExtensions.cs` |
| Password hashing (ASP.NET Identity) | `UserManager` / EF stores | `src/Infrastructure/DependencyInjection.cs`, `src/Infrastructure/Services/UserAccountService.cs` |
| User: Id, FullName, Email, PasswordHash | `ApplicationUser` extends `IdentityUser<Guid>` (Id, Email, PasswordHash from Identity) + `FullName` | `src/Domain/Entities/ApplicationUser.cs`, `src/Infrastructure/Persistence/Configurations/ApplicationUserConfiguration.cs` |

---

## Project module

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| Entity: Id, Name, Description, CreatedAt, UserId | `Project` | `src/Domain/Entities/Project.cs`, `src/Infrastructure/Persistence/Configurations/ProjectConfiguration.cs` |
| CRUD APIs | Versioned routes under `/api/v1/projects` | `src/Api/Controllers/ProjectsController.cs`, `src/Application/Features/Projects/**` |
| User can only access own projects | Handlers filter on `ICurrentUserService.UserId` | `src/Application/Features/Projects/**/*Handler.cs`, `src/Infrastructure/Services/CurrentUserService.cs` |
| Pagination | `PaginatedList<T>` + query parameters | `src/Application/Features/Projects/Queries/GetProjects/*`, `src/Api/Controllers/ProjectsController.cs` |
| Validation | FluentValidation on commands/queries | `src/Application/Features/Projects/**/*Validator.cs` |
| Redis cache for “Get all projects” | Cache key per user + page; invalidate on project mutations | `src/Application/Features/Projects/Queries/GetProjects/GetProjectsQueryHandler.cs`, `src/Infrastructure/Services/RedisCacheService.cs` |

---

## Task module

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| Entity: Id, Title, Description, Status, DueDate, Priority, ProjectId | `TaskItem` | `src/Domain/Entities/TaskItem.cs`, `src/Infrastructure/Persistence/Configurations/TaskItemConfiguration.cs` |
| Enums per spec | **`TaskItemStatus`**, **`TaskPriority`** | `src/Domain/Enums/TaskItemStatus.cs`, `src/Domain/Enums/TaskPriority.cs` |
| APIs: create, update status, list by project, delete | Routes on `TasksController` | `src/Api/Controllers/TasksController.cs`, `src/Application/Features/Tasks/**` |
| Validation | FluentValidation | `src/Application/Features/Tasks/**/*Validator.cs` |
| Relationships + FK | EF configurations, cascade rules | `src/Infrastructure/Persistence/Configurations/TaskItemConfiguration.cs`, `ProjectConfiguration.cs` |

---

## Database

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| Code First + migrations | EF migrations assembly | `src/Infrastructure/Persistence/Migrations/`, `src/Infrastructure/DependencyInjection.cs` |
| `IEntityTypeConfiguration<>` | `ApplyConfigurationsFromAssembly` | `src/Infrastructure/Persistence/Configurations/*.cs`, `src/Infrastructure/Persistence/ApplicationDbContext.cs` |

---

## Cross-cutting (bonus / ops)

| Requirement | Implementation | Primary locations |
|-------------|----------------|-------------------|
| Docker | Multi-stage build | `Dockerfile` |
| API versioning | URL segment `v{version}` | `src/Api/Extensions/ServiceCollectionExtensions.cs`, controllers `[ApiVersion("1.0")]` |
| Serilog | Console + rolling file | `src/Api/Program.cs`, `src/Api/appsettings.json` |
| Health checks | SQL Server + Redis | `src/Api/Extensions/ServiceCollectionExtensions.cs`, `src/Api/Extensions/WebApplicationExtensions.cs` |

---

## Quick endpoint index (v1)

All routes use the version prefix, e.g. `/api/v1/...` (see `README.md` for the full table).

| Area | HTTP | Route pattern |
|------|------|----------------|
| Auth | POST | `/api/v1/auth/register`, `/api/v1/auth/login` |
| Projects | CRUD | `/api/v1/projects`, `/api/v1/projects/{id}` |
| Tasks | POST/GET | `/api/v1/projects/{projectId}/tasks` |
| Tasks | PATCH | `/api/v1/tasks/{id}/status` |
| Tasks | DELETE | `/api/v1/tasks/{id}` |

---

## Enum naming (aligned with specification)

| Spec name | C# type | File |
|-----------|---------|------|
| `TaskItemStatus` (Pending, InProgress, Completed) | `TaskItemStatus` | `src/Domain/Enums/TaskItemStatus.cs` |
| `TaskPriority` (Low, Medium, High) | `TaskPriority` | `src/Domain/Enums/TaskPriority.cs` |
