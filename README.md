# One·Degree

Warm introductions between friends. A mutual friend introduces two people, both say yes, and they start chatting. The friend who made the intro earns points.

This repository is also a deliberate practice ground for software engineering (.NET, React, PostgreSQL) and platform engineering (Docker, Kubernetes, CI/CD) toward CKAD and CKA. The roadmap lives in the project's planning doc.

## Run it

You need **Docker** and nothing else.

```bash
docker compose up --build
```

| What | URL |
| --- | --- |
| Web app | http://localhost:3000 |
| API explorer (Scalar) | http://localhost:5080/scalar |
| Health | http://localhost:5080/health/ready |
| PostgreSQL | `localhost:5432`, user, password and db `onedegree` |

The API applies database migrations on startup in this setup. Stop with `Ctrl+C`; add `-v` to `docker compose down -v` to wipe the database.

## Develop without containers

Needs the .NET 10 SDK and Node 22. Run PostgreSQL from compose and the apps on your machine for fast reloads:

```bash
docker compose up -d postgres
dotnet run --project src/api/OneDegree.Api          # http://localhost:5080
cd src/web && npm install && npm run dev            # http://localhost:5173, proxies /api to :5080
```

## Test

```bash
dotnet test                       # unit, architecture and integration tests (integration needs Docker)
cd src/web && npm test            # Vitest + React Testing Library
```

## Repository layout

```
src/
  api/
    OneDegree.Domain/           Entities, value objects, domain rules. No dependencies.
    OneDegree.Application/      Use cases (commands, queries, handlers), ports (interfaces).
    OneDegree.Infrastructure/   EF Core + PostgreSQL, implementations of the ports.
    OneDegree.Api/              HTTP endpoints, composition root, Dockerfile.
  web/                          React + TypeScript + Tailwind CSS (Vite), Dockerfile, nginx config.
tests/
  OneDegree.Domain.UnitTests/
  OneDegree.Application.UnitTests/
  OneDegree.Api.IntegrationTests/   Real PostgreSQL via Testcontainers.
  OneDegree.ArchitectureTests/      Enforces the dependency rule below.
deploy/                         Kubernetes manifests and Helm chart (you build these in Phase 2 and 3).
docs/
  adr/                          Architecture Decision Records.
  rfc/                          Design proposals, written before code.
.github/                        CI, PR and issue templates, Dependabot.
```

## Architecture in one picture

```
Api  ──>  Infrastructure  ──>  Application  ──>  Domain
 └──────────────────────────────>┘
```

Dependencies only point inward. The Domain knows nothing about EF Core, HTTP or the database. `ArchitectureTests` fails the build if that rule is broken.

A request flows: endpoint → handler (`ICommandHandler` / `IQueryHandler`) → domain entity enforces rules → repository → `IUnitOfWork.SaveChangesAsync`. Expected failures return a `Result` with an `Error`, which the API maps to RFC 9457 problem details. Exceptions are for bugs.

## Adding a feature (the pattern to copy)

The `Profiles` slice is the reference. For a new use case:

1. Domain: add or change the entity and its errors (`Domain/<Module>/`), with unit tests.
2. Application: add `<UseCase>Command` or `Query`, its validator and handler (`Application/<Module>/<UseCase>/`), with handler tests.
3. Infrastructure: EF configuration and repository; then `dotnet ef migrations add <Name> -p src/api/OneDegree.Infrastructure -s src/api/OneDegree.Api -o Persistence/Migrations` (run `dotnet tool restore` once first).
4. Api: map the endpoint in `Endpoints/`, add an integration test.
5. Web: a feature folder under `src/web/src/features/<module>/` with its API hooks and components.

## Conventions

See [CONTRIBUTING.md](CONTRIBUTING.md) for branching, commits and reviews, and [docs/adr](docs/adr) for why things are the way they are.
