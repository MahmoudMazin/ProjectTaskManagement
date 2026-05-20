# Project & Task Management API — Architecture

## Overview

Production-ready **ASP.NET Core Web API** (.NET 9) for authenticated users to manage **Projects** and **Tasks**, built with **Clean Architecture**, **CQRS (MediatR)**, and **SQL Server** via **Entity Framework Core**.

## Solution layout

```
ProjectTaskManagement/
├── ProjectTaskManagement.sln
├── README.md
├── ARCHITECTURE.md
├── docker-compose.yml
├── Dockerfile
├── src/
│   ├── Api/                          # HTTP boundary, middleware, DI composition root
│   ├── Application/                  # Use cases, CQRS, validation, DTOs, abstractions
│   ├── Domain/                       # Entities, enums, domain rules (no dependencies)
│   └── Infrastructure/             # EF Core, Identity, JWT, Redis, repositories
└── tests/
    └── ProjectTaskManagement.Application.UnitTests/
```

## Layer responsibilities

| Layer | Responsibility | Depends on |
|-------|----------------|------------|
| **Domain** | `ApplicationUser`, `Project`, `TaskItem`, `TaskItemStatus`, `TaskPriority`, base types | Nothing |
| **Application** | Commands/queries, handlers, validators, `Result`, `ApiResponse`, interfaces | Domain |
| **Infrastructure** | DbContext, configurations, generic repo + UoW, Identity, JWT, Redis cache | Application (+ Domain via Application) |
| **Api** | Controllers, exception middleware, Swagger, versioning, health checks, Serilog | Application, Infrastructure |

**Dependency rule:** dependencies point inward. Domain has zero project references.

## Clean Architecture diagram

```mermaid
flowchart TB
    subgraph Api["Api (Presentation)"]
        C[Controllers]
        M[Exception Middleware]
        SW[Swagger / Versioning]
    end

    subgraph App["Application"]
        CMD[Commands]
        QRY[Queries]
        H[MediatR Handlers]
        V[FluentValidation]
        DTO[DTOs + AutoMapper]
        R[Result / ApiResponse]
    end

    subgraph Dom["Domain"]
        E[Entities + Enums]
    end

    subgraph Infra["Infrastructure"]
        DB[(SQL Server)]
        EF[EF Core DbContext]
        REP[Generic Repository + UoW]
        ID[ASP.NET Identity]
        JWT[JWT Token Service]
        REDIS[(Redis Cache)]
    end

    C --> H
    H --> REP
    REP --> EF
    EF --> DB
    H --> ID
    H --> JWT
    QRY --> REDIS
    H --> E
    REP --> E
```

## Cross-cutting patterns

### CQRS + MediatR

- **Commands:** create/update/delete, status changes (writes).
- **Queries:** get by id, paginated list, tasks by project (reads).
- One handler per request; controllers only send `IRequest` via `IMediator`.

### Result pattern

```csharp
Result<T>           // Success with value, or Failure with errors
Result              // Success / Failure without payload
```

Handlers return `Result` / `Result<T>`. Controllers map to `ApiResponse<T>` with consistent HTTP status codes.

### Generic response wrapper

```json
{
  "success": true,
  "message": "Optional message",
  "data": { },
  "errors": []
}
```

### FluentValidation pipeline

`ValidationBehavior<TRequest,TResponse>` runs all validators before the handler. Failures short-circuit with `Result` failure (no handler execution).

### Repository + Unit of Work

- `IGenericRepository<T>` — CRUD + `IQueryable` for specifications.
- `IUnitOfWork` — `SaveChangesAsync`, transaction boundary.
- Concrete implementations live in **Infrastructure** only.

### Global exception handling

`ExceptionHandlingMiddleware` catches unhandled exceptions, logs via Serilog, returns `ApiResponse` with safe messages (detailed only in Development).

## Domain model

### ApplicationUser (Identity)

| Field | Type | Notes |
|-------|------|-------|
| Id | `Guid` | PK |
| FullName | `string` | Profile |
| Email | `string` | Unique, login |
| PasswordHash | `string` | Via Identity (`PasswordHash` column) |

### Project

| Field | Type | Notes |
|-------|------|-------|
| Id | `Guid` | PK |
| Name | `string` | Required, max length |
| Description | `string?` | Optional |
| CreatedAt | `DateTime` | UTC |
| UserId | `Guid` | FK → ApplicationUser |

**Rules:** user may only access projects where `UserId == current user`.

### TaskItem

| Field | Type | Notes |
|-------|------|-------|
| Id | `Guid` | PK |
| Title | `string` | Required |
| Description | `string?` | Optional |
| Status | `TaskItemStatus` | Pending, InProgress, Completed |
| DueDate | `DateTime?` | Optional |
| Priority | `TaskPriority` | Low, Medium, High |
| ProjectId | `Guid` | FK → Project (cascade delete) |

**Rules:** task operations verify project ownership through `Project.UserId`.

### Enums

- `TaskItemStatus`: Pending, InProgress, Completed  
- `TaskPriority`: Low, Medium, High  

## Application feature folders

```
Application/
├── Common/
│   ├── Behaviors/          # ValidationBehavior
│   ├── Exceptions/         # NotFoundException, ForbiddenException, etc.
│   ├── Interfaces/         # ICurrentUserService, IJwtTokenService, ICacheService
│   ├── Mappings/           # AutoMapper profiles
│   └── Models/
│       ├── ApiResponse.cs
│       ├── PaginatedList.cs
│       └── Result.cs
├── Features/
│   ├── Auth/
│   │   ├── Commands/       # Register, Login
│   │   ├── DTOs/
│   │   └── Validators/
│   ├── Projects/
│   │   ├── Commands/       # Create, Update, Delete
│   │   ├── Queries/        # GetAll (paginated), GetById
│   │   ├── DTOs/
│   │   └── Validators/
│   └── Tasks/
│       ├── Commands/       # Create, UpdateStatus, Delete
│       ├── Queries/        # GetByProject
│       ├── DTOs/
│       └── Validators/
└── DependencyInjection.cs
```

## Infrastructure layout

```
Infrastructure/
├── Identity/
│   └── ApplicationUser.cs
├── Persistence/
│   ├── ApplicationDbContext.cs
│   ├── Configurations/     # IEntityTypeConfiguration<T>
│   ├── Repositories/
│   │   ├── GenericRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Migrations/
│   └── Seed/               # Optional initial data
├── Services/
│   ├── JwtTokenService.cs
│   ├── CurrentUserService.cs
│   └── RedisCacheService.cs
└── DependencyInjection.cs
```

## API layout

```
Api/
├── Controllers/
│   ├── AuthController.cs
│   ├── ProjectsController.cs
│   └── TasksController.cs
├── Extensions/
│   ├── ServiceCollectionExtensions.cs   # AddApplication, AddInfrastructure, Swagger, JWT
│   └── WebApplicationExtensions.cs        # Migrate, seed, pipeline
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── appsettings.json
├── appsettings.Development.json.example
└── Program.cs
```

## Security

1. **Register / Login** — ASP.NET Core Identity with password hashing.
2. **JWT** — signed tokens; claims: `sub` (user id), `email`, `name`.
3. **Authorization** — `[Authorize]` on project/task endpoints; handlers enforce ownership.
4. **Swagger** — Bearer scheme for testing authenticated endpoints.

## API surface (v1)

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/v1/auth/register` | Register user |
| POST | `/api/v1/auth/login` | Login, returns JWT |
| POST | `/api/v1/projects` | Create project |
| GET | `/api/v1/projects` | Paginated list (Redis-cached) |
| GET | `/api/v1/projects/{id}` | Get by id |
| PUT | `/api/v1/projects/{id}` | Update |
| DELETE | `/api/v1/projects/{id}` | Delete |
| POST | `/api/v1/projects/{projectId}/tasks` | Create task |
| GET | `/api/v1/projects/{projectId}/tasks` | List tasks |
| PATCH | `/api/v1/tasks/{id}/status` | Update status |
| DELETE | `/api/v1/tasks/{id}` | Delete task |

## Database

- **Provider:** SQL Server  
- **Approach:** Code First + migrations from **Api** startup project  
- **Configurations:** fluent API per entity (`ProjectConfiguration`, `TaskItemConfiguration`)  
- **Indexes:** `Project.UserId`, `TaskItem.ProjectId`, unique `Email`  

## Bonus infrastructure

| Feature | Implementation |
|---------|----------------|
| Docker | Multi-stage `Dockerfile` + `docker-compose` (API, SQL Server, Redis) |
| API versioning | `Asp.Versioning` — default v1, URL segment `api/v{version}` |
| Serilog | Console + rolling file, request logging |
| Redis | Cache `GetAllProjects` query; invalidate on project mutations |
| Health checks | `/health` — SQL Server + Redis |

## Testing strategy

- **Unit tests** (xUnit + Moq + FluentAssertions): validators, handlers (mocked `IUnitOfWork`, `ICurrentUserService`).
- Integration tests (optional later): WebApplicationFactory + Testcontainers.

## Implementation phases (step-by-step)

| Step | Scope |
|------|--------|
| **1** | Solution structure + this document *(current)* |
| **2** | Domain layer (entities, enums, base types) |
| **3** | Application common (Result, ApiResponse, behaviors, interfaces) |
| **4** | Infrastructure persistence (DbContext, configurations, repository, UoW) |
| **5** | Auth (Identity, JWT, register/login) |
| **6** | Projects feature (CQRS, validation, pagination, Redis) |
| **7** | Tasks feature (CQRS, validation, ownership) |
| **8** | Api layer (controllers, middleware, Program.cs, Swagger, health) |
| **9** | EF migrations, seed, appsettings |
| **10** | Docker, README, unit tests |

Confirm each step before proceeding to the next.
