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

## 2026-12-18 — Onion architecture with CQRS (requested by Samir)

The plan listed `Domain, Data, Ai, Api, Mcp`. Replaced by `Domain, Application, Infrastructure, Api, Mcp`. Dependencies point inward only, enforced by `ArchitectureTests`. Commands and queries live in Application with hand-written handlers and a small dispatcher (no MediatR: it is now a paid library).

Mapping for the later tasks in the plan:
- `Brigade.Data/MongoKitchenRepository.cs` → `Brigade.Infrastructure/` (the `IKitchenRepository` interface lives in Application).
- `Brigade.Ai/Rag`, `Agent`, `Extraction`, `Telemetry` → `Brigade.Infrastructure/` (same sub-folders); the use cases (`AskQuestion`, `ProposeOrder`, ...) are queries/commands in Application.
- Endpoints in `Brigade.Api` and tools in `Brigade.Mcp` only call Application handlers.

## 2026-12-18 — Graphify hooks portable

`.claude/settings.json` no longer hard-codes `/Users/samir/...`: the hook runs `graphify` from `PATH` and does nothing when it is missing.

## 2026-12-18 — Task 2 rulings

- `AllergenService.ForRecipe` and `CostService.FoodCostPercent` take the ingredient dictionary as an extra argument: the plan signatures could not know an ingredient's allergens or cost. Cost: a sub-recipe line costs `Quantity x` the sub-recipe cost. After review, data errors (dangling id, cycle in costing, non-positive price) throw `KitchenDataException` naming the id instead of failing opaquely or understating the cost; the allergen walk tolerates cycles.
- `IKitchenRepository` also has `ListRecipesAsync` and `ListIngredientsAsync` (the menu handler needs them) and every method takes a `CancellationToken`.
- No dispatcher: endpoints get `IQueryHandler<,>` injected directly. A dispatcher would be single-use code today.
- `MenuItemDto` lives in Application (`Brigade.Application.Menu`), not in the API.
- Seed data: `SeedCatalog` (code) is the source; `data/seed/seed-v2.json` is its committed output. Bump `SeedCatalog.Version` when the data changes.
- Food cost sanity test accepts 10 to 45 percent: cheap dishes such as soup legitimately run low.
- `/` redirects to `/menu` and the create-next-app template assets were removed.

## 2026-12-18 — Design: Apple-style tokens from the Mijoté prompt, applied to Brigade (requested by Samir)

Samir supplied a design prompt for a recipe site called Mijoté. Only its design language is used for Brigade: colour, type and radius tokens, translucent sticky bar, pill buttons, 28 px cards, yellow focus ring. The UI stays in English (English-only repo rule). Not taken: the Mijoté page itself, French copy, Tailwind (plain CSS variables and CSS modules are enough), the plate illustrations.
- Tokens live in `web/app/globals.css`; the shared bar is `web/components/SiteNav.tsx`.
- The high food cost colour is berry `#8E1F3F` (palette colour) instead of orange.
- The nav only links to screens that exist; add Chef AI, Quality and Stock links as their tasks land.

## 2026-12-18 — Menu screen follows the Mijoté layout (requested by Samir)

Samir supplied a rendered Mijoté export as the target look. The Menu page now has: hero with one pill button, a black card featuring the dish with the most allergens, a search box and filter chips (All, No allergen, Food cost under 20 %, Food cost over 35 %), colour tiles with a decorative plate per dish (colours picked from a fixed palette by dish id, `web/lib/plate.ts`), a black band and a footer. Filtering is client-side in `MenuExplorer.tsx`; the page itself stays a server component.
Not taken: the Mijoté recipe page, subscription form and servings counter (no matching Brigade feature), French copy. Two dishes can share a tile colour (palette of 8, hash by id); cosmetic.

## 2026-12-18 — Recipe names in French (requested by Samir)

Recipe names in the seed (dishes and sub-recipes) are French, like the supplier names: it is a French kitchen. Ingredient names and everything written in prose stay English. This is data, not documentation, so the English-only rule still holds. Seed data is now version 2 (`data/seed/seed-v2.json`).

## 2026-12-18 — Task 3 rulings (MCP server)

- Tools call Application query handlers (`Brigade.Application.Kitchen`), not the repository: `GetRecipe`, `ListStock`, `GetAllergens`, `GetFoodCost`. The MCP project never touches MongoDB code directly.
- Handlers throw `KitchenDataException` for an unknown id; `KitchenTools` turns it into a tool result with `isError: true` and the message. A database timeout (MongoDB unreachable) becomes a tool error that says so; other exceptions are real bugs and still propagate. A non-positive price is rejected in the handler with a message naming the price.
- Official SDK `ModelContextProtocol` 2.5.0, stdio transport, logs on stderr (stdout is the protocol).
- Tools return JSON text (enums as strings).
- Checked by hand over stdio (initialize, tools/list, four tool calls against the seeded database). The MCP inspector command is documented in the README but was not run here.

## 2026-12-18 — Task 4 rulings (RAG and Chef AI)

- Provider (Samir's choice): Ollama on the machine, `llama3.2:3b` for chat and `nomic-embed-text` for embeddings. No API key, no cost. Everything goes through `IChatClient` and `IEmbeddingGenerator`; only `AiSetup` knows Ollama.
- The plan's `RagService.AskAsync` is `AskQuestionHandler` in Application (`IQueryHandler<AskQuestionQuery, RagAnswer>`). It uses `KnowledgeBase` (embedding plus reciprocal rank fusion) over `IKnowledgeStore`; `MongoKnowledgeStore` (two raw queries) and `KnowledgeIndexer` live in Infrastructure. Task 5 consumes the handler.
- Reranking: the spec lists it, but the only reranking is the rank fusion. A separate LLM or cross-encoder rerank is not built; with a 3B local model it would be slow and unreliable. The Task 5 evaluations decide whether it is needed.
- Refusal rule: the best vector score must reach 0.83, or the question is refused without calling the model. The model can also refuse with `NOT_IN_SOURCES`. Calibrated after review on 12 on-topic and 12 off-topic questions, with the nomic prefixes (`search_query: `, `search_document: `): on-topic scores 0.839 to 0.935, off-topic 0.738 to 0.826 (the worst off-topic ones are kitchen questions: grilling a steak 0.826, sharpening a knife 0.818). The margin is only 0.013, so this gate is a first filter, not a guarantee: the model refusal and the mandatory citation are the second and third. The Task 5 golden set must widen the sample. Without the prefixes the scores were not separable.
- Citations: the numbers `[n]` the model writes select the sources; one entry per file; the excerpt is plain text of about 200 characters. An answer with no valid marker is refused (after review: an answer that cites nothing could be invented, and a made-up source would give it false authority).
- Knowledge files are served by `GET /api/knowledge/{file}` so the sources are clickable. Only a `.md` file directly in the folder is served (path traversal is tested).
- Browser tests mock `/api/chat`: the model is not under test there, the .NET tests cover answers with fake models.
- Search indexes are created with retries and a wait for `queryable` (the Atlas local search engine starts late, see the Task 1 decision).
- Failures (after review): if the embedding model, the search store or the chat model fails, the handler throws `AssistantUnavailableException`; the API logs the cause and answers 503 with no details; the page shows a message. A missing collection or search index returns an empty result (MongoDB does not raise an error), which is a refusal; any other store error, such as a wrong vector size after changing the embedding model, is an error, not a refusal. Questions over 500 characters are refused before any search.
- Known limit: the 3B model sometimes refuses a question the rulebook does answer ("can I reheat rice twice"). Task 5 measures it; a larger model is a configuration change.
- Re-indexing drops the collection first: questions asked while it runs are refused.
- `dotnet test` now needs MongoDB running (store tests use throwaway databases) and the CI dotnet job starts it. Endpoint tests use `WebApplicationFactory` (Microsoft.AspNetCore.Mvc.Testing 10.x: the 11.x package targets .NET 11).
