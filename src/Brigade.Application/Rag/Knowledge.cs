using Microsoft.Extensions.AI;

namespace Brigade.Application.Rag;

public record KnowledgeChunk(string Id, string Source, string Text);

/// <summary>Score is the store's own: cosine similarity from 0 to 1 for vector search, a relevance score for text search.</summary>
public record ScoredChunk(KnowledgeChunk Chunk, double Score);

public interface IKnowledgeStore
{
    Task<IReadOnlyList<ScoredChunk>> VectorSearchAsync(ReadOnlyMemory<float> embedding, int limit, CancellationToken ct);
    Task<IReadOnlyList<ScoredChunk>> TextSearchAsync(string query, int limit, CancellationToken ct);
}

public record KnowledgeSearchResult(IReadOnlyList<KnowledgeChunk> Chunks, double BestVectorScore);

/// <summary>Hybrid search: semantic and keyword results merged by reciprocal rank fusion.</summary>
public class KnowledgeBase(IKnowledgeStore store, IEmbeddingGenerator<string, Embedding<float>> embeddings, RagOptions options)
{
    private const int RrfK = 60;

    public async Task<KnowledgeSearchResult> SearchAsync(string question, int limit, CancellationToken ct)
    {
        var embedding = (await embeddings.GenerateAsync([options.QueryPrefix + question], cancellationToken: ct))[0].Vector;
        var candidates = limit * 3;
        var vectorSearch = store.VectorSearchAsync(embedding, candidates, ct);
        var textSearch = store.TextSearchAsync(question, candidates, ct);
        await Task.WhenAll(vectorSearch, textSearch);
        var (vector, text) = (vectorSearch.Result, textSearch.Result);

        var fused = new Dictionary<string, (KnowledgeChunk Chunk, double Score)>();
        foreach (var ranking in new[] { vector, text })
            for (var rank = 0; rank < ranking.Count; rank++)
            {
                var chunk = ranking[rank].Chunk;
                var add = 1.0 / (RrfK + rank + 1);
                fused[chunk.Id] = (chunk, fused.TryGetValue(chunk.Id, out var seen) ? seen.Score + add : add);
            }

        var top = fused.Values.OrderByDescending(f => f.Score).Take(limit).Select(f => f.Chunk).ToList();
        return new KnowledgeSearchResult(top, vector.Count == 0 ? 0 : vector.Max(v => v.Score));
    }
}
