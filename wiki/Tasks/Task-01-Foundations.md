# Task 1 — Foundations and tooling

Back to [[00-Overview]]. Decisions: [[Decisions]].

## Demoable

- `docker compose up -d` starts MongoDB Atlas local with vector search.
- `dotnet build` builds the solution (Domain, Data, Ai, Api, Mcp, Tests).
- `cd web && npm run build` builds the Next.js app.
- CI runs `dotnet test` and `npm test` on push.
- `CLAUDE.md` holds the four guidelines plus the Brigade section; Graphify hooks are wired.

## Checks

- MongoDB vector search: passed (see [[Decisions]]).
- Graphify integration: passed, code-only (see [[Decisions]]).
