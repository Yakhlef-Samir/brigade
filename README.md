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
ollama pull nomic-embed-text && ollama pull llama3.2:3b   # local models for Chef AI (about 2.3 GB)
dotnet run --project tools/SeedGenerator -- index-knowledge # embed data/knowledge/*.md into MongoDB
dotnet run --project src/Brigade.Api --launch-profile http   # API on http://localhost:5100
cd web && npm install && npm run dev                   # web on http://localhost:3100
```

## Chef AI (RAG)

`/chef` answers hygiene and allergen questions from the fictional rulebook in `data/knowledge/*.md`: hybrid search (MongoDB vector search plus Atlas Search, merged by reciprocal rank fusion), a local model through Ollama, sources shown and clickable. A question the rulebook cannot answer is refused, and so is an answer that cites no source. Questions are limited to 500 characters; if Ollama or MongoDB is down the API answers 503 and the page says so. Needs Ollama running with the two models above, and the knowledge indexed once. Models and endpoint are configurable (`Ollama:Endpoint`, `Ollama:ChatModel`, `Ollama:EmbeddingModel`); the code only depends on `IChatClient`.

## MCP server

`src/Brigade.Mcp` exposes the kitchen data to any MCP client over stdio. Tools: `get_recipe(id)`, `list_stock()`, `get_allergens(recipeId)`, `get_food_cost(recipeId, price)`. A bad id comes back as a tool error (`isError: true`), never as a crash. It needs MongoDB running and seeded.

Build it once first, so a client never waits for (or reads the output of) a build on startup:

```bash
dotnet build src/Brigade.Mcp
```

Try it with the MCP inspector (opens a web UI):

```bash
npx @modelcontextprotocol/inspector dotnet run --no-build --project src/Brigade.Mcp
```

To plug it into Claude Code: `claude mcp add brigade -- dotnet run --no-build --project /absolute/path/to/src/Brigade.Mcp`.

The server uses `mongodb://localhost:27017/?directConnection=true`. A client starts it from any folder, so to use another database set the environment variable `ConnectionStrings__Mongo` in the client's server configuration.

Tests: `dotnet test` (needs MongoDB running; no Ollama), `cd web && npm test` (Playwright; starts the API and the web app, needs MongoDB seeded).
`dotnet run --project tools/SeedGenerator` regenerates the seed JSON from `SeedCatalog`.

Connection string: `mongodb://localhost:27017/?directConnection=true`.
