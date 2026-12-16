# ADR 0003: Docker Compose for local development, Kubernetes for deployment

- Status: Accepted
- Date: 2026-12-16

## Context

Running the project should need one command and only Docker installed. Kubernetes is the deployment target, but a local cluster is slow to iterate on and is a learning goal in itself.

## Decision

`compose.yaml` runs PostgreSQL, the API and the web app. The API applies migrations on startup when `Database:MigrateOnStartup` is true, which compose sets. Kubernetes manifests live in `deploy/` and are written by hand in Phase 2, where migrations move to a Kubernetes Job.

## Consequences

- Same container images run in compose and in Kubernetes; only configuration differs.
- Migrate-on-startup is not safe with several replicas; it must be off in Kubernetes.
