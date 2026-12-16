# ADR 0002: Result pattern and plain handlers, no mediator library

- Status: Accepted
- Date: 2026-12-16

## Context

Use cases need a consistent shape, and expected failures (validation, not found, conflict) need to reach the API without exceptions. MediatR is a common choice but moved to a commercial licence in 2025, and its indirection makes call stacks harder to follow.

## Decision

Use cases implement `ICommandHandler<TCommand, TResponse>` or `IQueryHandler<TQuery, TResponse>` and return `Result<T>`. Handlers are registered by assembly scan and injected directly into endpoints. Expected failures are `Error` values; exceptions are for bugs and infrastructure faults, handled once by `GlobalExceptionHandler`.

## Consequences

- "Go to definition" from an endpoint lands in the handler.
- Cross-cutting behaviour (logging, transactions) is added with decorators when needed, not pipeline magic.
- Every new handler must be `internal sealed`; an architecture test enforces it.
