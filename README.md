# AIAssist

AIAssist is a master thesis project built on .NET 10 and ASP.NET Core, implementing an AI@Scale Agent Factory — a backend platform for managing AI agents. The solution follows Clean Architecture principles and uses .NET Aspire for local orchestration.

---

## Solution Structure

```
AIAssist-development/
├── AIAssist.Docker/                        # Docker Compose configuration
├── AIAssist.Factory/                       # Agent Factory microservice
│   ├── src/
│   │   ├── AIAssist.Factory.API/           # REST API (controllers, DTOs, validators)
│   │   ├── AIAssist.Factory.Application/   # Application/business logic layer
│   │   ├── AIAssist.Factory.Domain/        # Domain models
│   │   ├── AIAssist.Factory.Infrastructure/# External service adapters
│   │   └── AIAssist.Factory.Persistence/   # Database access (EF Core)
│   └── tests/
│       └── AIAssist.Factory.IntegrationsTest/ # Integration tests
├── AIAssist.Hosting/
│   └── AIAssist.AppHost/                   # .NET Aspire AppHost orchestrator
└── AIAssist.Shared/
    └── src/
        ├── AIAssist.ServiceDefaults/        # Shared Aspire service defaults
        ├── AIAssist.Shared/                 # Common utilities
        ├── AIAssist.Shared.API/             # Shared API base classes and middleware
        ├── AIAssist.Shared.Application/     # Shared application interfaces and services
        ├── AIAssist.Shared.Domain/          # Shared domain base models
        ├── AIAssist.Shared.Infrastructure/  # Shared infrastructure helpers
        └── AIAssist.Shared.Persistence/     # Shared persistence base classes
```

---

## Tech Stack

| Component       | Technology                        |
|-----------------|-----------------------------------|
| Framework       | .NET 10 / ASP.NET Core            |
| Orchestration   | .NET Aspire 13                    |
| Database        | Microsoft SQL Server 2022         |
| ORM             | Entity Framework Core             |
| Validation      | FluentValidation                  |
| API Docs        | Swagger / OpenAPI                 |
| Containerisation| Docker / Docker Compose           |
| Code Quality    | SonarQube                         |
| Testing         | xUnit + Testcontainers            |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (running, with at least 4 GB RAM)
- Ports `1433` and `5000` available on your machine

### Run with Docker Compose

```bash
cd AIAssist.Docker

# Build and start all services
docker compose -f docker-compose.yml up -d --build

# View logs
docker compose -f docker-compose.yml logs -f

# Stop all services
docker compose -f docker-compose.yml down

# Stop and remove volumes (full reset — deletes all data)
docker compose -f docker-compose.yml down -v
```

> SQL Server takes ~40 seconds to initialise on first startup. The API waits for the health check to pass before starting.

### Run with .NET Aspire

```bash
cd AIAssist.Hosting/AIAssist.AppHost
dotnet run
```

The Aspire dashboard will open automatically and orchestrate both SQL Server and the Factory API.

---

## Access Points

| Service           | URL / Address                      |
|-------------------|------------------------------------|
| Agent Factory API | http://localhost:5000              |
| Swagger UI        | http://localhost:5000/swagger      |
| SQL Server        | `localhost,1433`                   |
| Aspire Dashboard  | http://localhost:15888 (Aspire)    |
| SonarQube UI      | http://localhost:9000              |

### SQL Server Connection (development)

| Field    | Value              |
|----------|--------------------|
| Server   | `localhost,1433`   |
| User     | `sa`               |
| Password | `P@ssword2026`     |
| Database | `AIAssist-db`      |

> These credentials are for development only. Change them before any production deployment.

---

## API Overview

The Agent Factory API exposes a RESTful CRUD interface for managing agents.

| Method   | Route           | Description         |
|----------|-----------------|---------------------|
| `POST`   | `/agent`        | Create a new agent  |
| `PUT`    | `/agent`        | Update an agent     |
| `DELETE` | `/agent/{id}`   | Delete an agent     |
| `GET`    | `/agent/{id}`   | Get agent details   |
| `GET`    | `/agent`        | List all agents     |
| `GET`    | `/health`       | Health check        |

Full interactive documentation is available via Swagger UI at `/swagger`.

---

## Running Tests

```bash
cd AIAssist.Factory/tests/AIAssist.Factory.IntegrationsTest
dotnet test
```

Integration tests use Testcontainers to spin up a real SQL Server instance automatically — no manual setup required.

---

## Code Quality — SonarQube

```bash
cd AIAssist.Docker

# Start SonarQube + PostgreSQL
docker compose -f docker-sonarcube-compose.yml up -d

# Stop
docker compose -f docker-sonarcube-compose.yml down
```

Access SonarQube at http://localhost:9000 (default credentials: `admin` / `admin`).

---

## Further Documentation

- [Docker Compose Setup](AIAssist.Docker/docker-compose-README.md) — detailed Docker instructions
- [Docker Build Reference](AIAssist.Docker/docker-build.md) — manual build steps and troubleshooting
