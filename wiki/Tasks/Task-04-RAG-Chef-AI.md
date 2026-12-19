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

## Review

No critical finding. Fixed after review: a clean 503 when Ollama or MongoDB fails, a 500-character question limit, the nomic prefixes, a real calibration of the relevance threshold (0.83, see [[Decisions]]), no swallowed MongoDB errors, refusal of answers with no citation, endpoint tests, a `nosniff` header, parallel searches, a browser timeout.
Known limits (measured, not hidden): the threshold margin is thin (0.013) and the 3B model sometimes refuses a question the rulebook answers. Task 5 (evaluations) is where both get measured properly.
