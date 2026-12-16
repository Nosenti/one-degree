# Contributing

## Workflow

1. Every change starts from a GitHub issue with acceptance criteria and a size (S, M, L). Split anything bigger than L.
2. Anything that changes more than one module, the data model or the platform needs an RFC in `docs/rfc` first. Decisions that stick become ADRs in `docs/adr`.
3. Branch from `main`: `feat/<issue>-short-name`, `fix/<issue>-short-name`, `chore/...`, `docs/...`.
4. Commit with [Conventional Commits](https://www.conventionalcommits.org): `feat(profiles): normalise interests`.
5. Open a PR using the template. CI must be green. Every PR gets a senior-level review before merge.
6. Squash-merge. Delete the branch.

## Definition of done

- Acceptance criteria met and demonstrated.
- Tests: domain rules have unit tests; endpoints have integration tests; UI behaviour has component tests.
- `dotnet format`, `npm run lint` and `npm run typecheck` pass. No new warnings (the build treats warnings as errors).
- Hot queries have an index and the `EXPLAIN ANALYZE` output is in the PR.
- Docs updated: README if setup changed, ADR if a decision was made.

## Branch protection on `main` (set in GitHub settings)

- Require a pull request and 1 approval.
- Require status checks: `API (build, format, test)`, `Web (lint, typecheck, test, build)`.
- No force pushes, no direct pushes.
