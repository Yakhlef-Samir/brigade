# Brigade

Brigade is a fictional AI assistant for a professional restaurant kitchen: hygiene and allergen RAG, an MCP server, an agent with human approval, automated evaluations and delivery-note extraction. All data is fictional.

Design: [docs/superpowers/specs/2026-12-18-brigade-design.md](docs/superpowers/specs/2026-12-18-brigade-design.md) — Plan: [docs/superpowers/plans/2026-12-18-brigade.md](docs/superpowers/plans/2026-12-18-brigade.md) — Wiki: open `wiki/` as an Obsidian vault.

## Requirements

- .NET 10 SDK, Node 22, Docker (with a running daemon).

## Run

```bash
docker compose up -d      # MongoDB Atlas local on localhost:27017
dotnet build              # back end
dotnet test
cd web && npm install && npm run build   # front end
```

Connection string: `mongodb://localhost:27017/?directConnection=true`.
