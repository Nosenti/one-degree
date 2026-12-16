# ADR 0004: Tailwind CSS with the design's tokens

- Status: Accepted
- Date: 2026-12-16

## Context

The One-Degree design defines a warm palette, radii and fonts as CSS variables. We want fast UI work without drifting from the design.

## Decision

Use Tailwind CSS v4 through its Vite plugin. The design tokens are declared once in `src/web/src/styles/app.css` under `@theme`, which turns them into utilities such as `bg-accent` and `text-ink-2`. Components use those utilities, not raw colour values.

## Consequences

- One place to change the brand. Arbitrary values like `text-[#c0603a]` are a review smell.
- Repeated class groups are extracted into components, not `@apply` rules.
