# Task 4 — RAG on hygiene and allergens, Chef AI screen

Back to [[00-Overview]]. Decisions: [[Decisions]]. Previous: [[Task-03-MCP-Server]].

## Demoable

- `http://localhost:3100/chef`: type a question or click an example. The answer cites its source files; each is a link to the markdown rulebook page.
- Off-topic questions ("What is the capital of France?") are refused, without calling the model.
- `POST /api/chat` with `{"question": "..."}` returns `{text, citations, refused}`.

## How it fits together

- `data/knowledge/*.md`: the fictional rulebook (8 files, 32 chunks).
- Application: `Chunker`, `KnowledgeBase` (embed, vector plus text search, rank fusion), `AskQuestionHandler` (threshold, prompt, citations).
- Infrastructure: `MongoKnowledgeStore` (`$vectorSearch` and `$search`), `KnowledgeIndexer`, `AiSetup` (Ollama).
- Setup once: `ollama pull` two models, then `dotnet run --project tools/SeedGenerator -- index-knowledge`.
