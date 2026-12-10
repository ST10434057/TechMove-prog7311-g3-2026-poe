# TechMove Logistics Management System

TechMove is a full-stack application for managing logistics clients, contracts and service requests. An agreement must be signed before activation. An active, signed contract can accept a service request.

## What to explore

- Client and contract records, service-level agreements and contract statuses.
- PDF agreement uploads, file validation and downloads.
- Service requests with costs in US dollars and South African rand.
- A separate ASP.NET Core Web API with Entity Framework Core, SQL Server, Swagger and API-key authentication.

| Component | Source |
| --- | --- |
| MVC application | [Frontend](prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-1) |
| ASP.NET Core 8 API | [TechMove.Api](prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-master/TechMove.Api) |
| xUnit tests | [TechMove.Tests](prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-master/TechMove.Tests) |
| Local development stack | [Docker Compose](prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-master/docker-compose.yml) |

## Run locally

Install Docker with Docker Compose. From the repository root, switch to the directory that contains `docker-compose.yml` and create your local environment file.

```bash
cd prog7311-g3-2026-poe-ST10434057-master/prog7311-g3-2026-poe-ST10434057-master
cp .env.example .env
```

Set `MSSQL_SA_PASSWORD` and `GLMS_API_KEY` in `.env`, then start the stack.

```bash
docker compose up --build
```

Open the [MVC app](http://localhost:8080) or [Swagger UI](http://localhost:8081/swagger/index.html). With the .NET 8 SDK installed, run the tests from the same directory.

```bash
dotnet test TechMove.Tests/TechMove.Tests.csproj
```

Developed as an Emeris application-development project.
