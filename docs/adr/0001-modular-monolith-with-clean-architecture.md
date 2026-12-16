# ADR 0001: Modular monolith with Clean Architecture

- Status: Accepted
- Date: 2026-12-16

## Context

One developer builds and runs One-Degree. The product has clear modules (Profiles, Circle, Introductions, Chat, Gamification). We want the code to stay maintainable and to be splittable later, without paying the operational cost of microservices now.

## Decision

One ASP.NET Core API, layered as Domain, Application, Infrastructure and Api, with dependencies pointing inward only. Each module gets its own folder in each layer and its own PostgreSQL schema. Modules never read each other's tables. A separate worker service is added later for background work.

## Alternatives considered

| Option | Pros | Cons |
| --- | --- | --- |
| Microservices from day one | Independent deploys, practice for Kubernetes | Network, data consistency and ops cost with no team to justify it |
| Single project, no layers | Fastest start | Rules leak into controllers and EF; hard to test and to split |

## Consequences

- `ArchitectureTests` enforce the dependency rule in CI.
- Module boundaries are visible in the database (schemas), which makes a future split mechanical.
- The worker service in Phase 3 still gives a second deployable to practise multi-service Kubernetes.
