# Brigade

Brigade is a fictional AI assistant for a professional restaurant kitchen: hygiene and allergen RAG, an MCP server, an agent with human approval, automated evaluations and delivery-note extraction. All data is fictional.

Design: [docs/superpowers/specs/2026-12-18-brigade-design.md](docs/superpowers/specs/2026-12-18-brigade-design.md) — Plan: [docs/superpowers/plans/2026-12-18-brigade.md](docs/superpowers/plans/2026-12-18-brigade.md) — Wiki: open `wiki/` as an Obsidian vault.

## Requirements

- .NET 10 SDK (`global.json` pins it: a machine with only a newer major SDK fails), Node 22, Docker (with a running daemon).
- Optional: [Graphify](https://github.com/safishamsi/graphify) for the repo knowledge graph; run `/graphify .` to build it (`graphify-out/` is not committed).

## Run

```bash
docker compose up -d                                   # MongoDB Atlas local on localhost:27017
dotnet run --project tools/SeedGenerator -- import     # load the fictional dataset (data/seed/seed-v2.json)
dotnet run --project src/Brigade.Api --launch-profile http   # API on http://localhost:5100
cd web && npm install && npm run dev                   # web on http://localhost:3100
```

Tests: `dotnet test` (unit), `cd web && npm test` (Playwright; starts the API and the web app, needs MongoDB seeded).
`dotnet run --project tools/SeedGenerator` regenerates the seed JSON from `SeedCatalog`.

Connection string: `mongodb://localhost:27017/?directConnection=true`.
