# Project & Task Management API

Production-ready **.NET 9** backend for managing projects and tasks with **JWT authentication**, **Clean Architecture**, and **CQRS**.

## Tech stack

| Area | Technology |
|------|------------|
| Runtime | .NET 9, ASP.NET Core Web API |
| Data | EF Core 9, SQL Server |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Patterns | Clean Architecture, CQRS (MediatR), Repository + Unit of Work |
| Cross-cutting | FluentValidation, AutoMapper, Serilog, Redis, API versioning |
| Tests | xUnit, Moq, FluentAssertions |
| DevOps | Docker, Docker Compose |

## Solution structure

```
src/
 ├── Api/              # Controllers, middleware, Swagger, Program.cs
 ├── Application/      # Commands, queries, validators, DTOs
 ├── Domain/           # Entities, enums
 └── Infrastructure/   # EF Core, Identity, Redis, JWT
tests/
 └── ProjectTaskManagement.Application.UnitTests/
```

Design details: [ARCHITECTURE.md](./ARCHITECTURE.md)

Requirements ↔ code map: [REQUIREMENTS_TRACEABILITY.md](./REQUIREMENTS_TRACEABILITY.md)

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server 2022+ (or Docker)
- Redis 7+ (or Docker)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (optional, for full stack)

## Quick start (Docker — full stack)

```bash
docker compose up --build
```

| Service | URL |
|---------|-----|
| API | http://localhost:5080 |
| Swagger | http://localhost:5080/swagger |
| Health | http://localhost:5080/health |
| SQL Server | `localhost:1433` (sa / `Your_strong_password123`) |
| Redis | `localhost:6379` |

Migrations, roles, and demo data run automatically on API startup (Development).

## Quick start (local)

1. Start SQL Server and Redis (or `docker compose up -d sqlserver redis`).
2. Copy `src/Api/appsettings.Development.json.example` → `appsettings.Development.json` if needed.
3. Run:

```bash
dotnet restore
dotnet build
dotnet run --project src/Api
```

Swagger: https://localhost:7080/swagger

### Manual migration

```bash
dotnet ef database update --project src/Infrastructure --startup-project src/Api
```

## Demo account (Development)

| Field | Value |
|-------|-------|
| Email | `demo@example.com` |
| Password | `Password123!` |

Seeded when the database has no projects (Development only).

## API endpoints (v1)

### Auth (anonymous)

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/v1/auth/register` | Register user, returns JWT |
| POST | `/api/v1/auth/login` | Login, returns JWT |

### Projects (Bearer token required)

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/v1/projects` | Create project |
| GET | `/api/v1/projects?pageNumber=1&pageSize=10` | Paginated list (Redis-cached) |
| GET | `/api/v1/projects/{id}` | Get by id |
| PUT | `/api/v1/projects/{id}` | Update |
| DELETE | `/api/v1/projects/{id}` | Delete |

### Tasks (Bearer token required)

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/v1/projects/{projectId}/tasks` | Create task |
| GET | `/api/v1/projects/{projectId}/tasks` | List tasks |
| PATCH | `/api/v1/tasks/{id}/status` | Update status |
| DELETE | `/api/v1/tasks/{id}` | Delete task |

### Swagger authentication

1. Call **login** or **register**.
2. Copy `accessToken` from the response `data` object.
3. Click **Authorize** in Swagger and enter: `Bearer {your-token}`

## Response format

```json
{
  "success": true,
  "message": null,
  "data": { },
  "errors": []
}
```

## Run tests

```bash
dotnet test ProjectTaskManagement.sln
```

## Configuration

| Key | Description |
|-----|-------------|
| `ConnectionStrings:DefaultConnection` | SQL Server |
| `ConnectionStrings:Redis` | Redis for project list cache |
| `JwtSettings:Secret` | Min. 32 characters (HS256) |
| `JwtSettings:Issuer` / `Audience` | JWT validation |
| `JwtSettings:ExpiryMinutes` | Token lifetime |

## Logs

Serilog writes to console and rolling files under `src/Api/logs/` when running locally.

## Implementation status

All planned steps are complete (structure through Docker, tests, and documentation).

| Step | Description |
|------|-------------|
| 1–9 | Architecture, domain, application, infrastructure, features, API, migrations |
| 10 | Docker, unit tests, README |

## License

MIT (adjust as needed).
