# Decisions

Log of decisions taken while building Brigade. See also [[00-Overview]].

## 2026-12-18 — MongoDB vector search in the Atlas local container: confirmed

`mongodb/mongodb-atlas-local` supports `createSearchIndex` (`vectorSearch` and regular Atlas Search), `$vectorSearch` and `$search`. A test collection with 2 documents returned exactly one result for a cosine query.
Caveat: the container reports healthy before the search engine (mongot) is ready. The first `createSearchIndex` right after start failed with `gRPC stream establishment was cancelled`; it worked about 30 seconds later. Code that creates indexes must retry, and tests must wait for `queryable: true`.

## 2026-12-18 — Graphify integration: works, code-only for now

`graphify` is installed as a uv tool. `graphify claude install` adds a section to `CLAUDE.md` and PreToolUse hooks in `.claude/settings.json`, so the assistant checks `graphify-out/GRAPH_REPORT.md` before searching. The first run on the scaffold built a graph from code only (AST, local, no LLM).
Not done yet: semantic extraction of docs and images, which sends them to an LLM. There is little to map at this stage; run it when the code exists (Task 8 uses the report for the architecture diagram).
Open item: the scaffold graph is dominated by config JSON (`tsconfig`, `package.json`), not code; it will improve as code lands.

## 2026-12-18 — `graphify-out/` is not committed

It is generated, changes at every rebuild and would add noisy diffs. It is git-ignored; a fresh clone runs `/graphify .` to rebuild it.

## 2026-12-18 — Toolchain

- .NET 10 SDK pinned by `global.json` (`rollForward: latestFeature`). The dev machine only had .NET 11, so the 10.0 SDK was installed into `~/.dotnet`; put it first in `PATH`.
- Node 22 LTS for `web/`.
- Docker needs a running daemon (colima on the dev machine).
