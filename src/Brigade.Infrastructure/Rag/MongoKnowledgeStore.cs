using Brigade.Application.Rag;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Brigade.Infrastructure.Rag;

public record KnowledgeDocument(string Id, string Source, string Text, float[] Embedding);

public class MongoKnowledgeStore(IMongoDatabase db) : IKnowledgeStore
{
    public const string CollectionName = "knowledge";
    public const string VectorIndex = "knowledge-vector";
    public const string TextIndex = "knowledge-text";

    private IMongoCollection<BsonDocument> Collection => db.GetCollection<BsonDocument>(CollectionName);

    public Task<IReadOnlyList<ScoredChunk>> VectorSearchAsync(ReadOnlyMemory<float> embedding, int limit, CancellationToken ct) =>
        RunAsync(new BsonDocument("$vectorSearch", new BsonDocument
        {
            { "index", VectorIndex },
            { "path", "Embedding" },
            { "queryVector", new BsonArray(embedding.ToArray().Select(f => (double)f)) },
            { "numCandidates", Math.Max(limit * 10, 50) },
            { "limit", limit },
        }), "vectorSearchScore", ct);

    public Task<IReadOnlyList<ScoredChunk>> TextSearchAsync(string query, int limit, CancellationToken ct) =>
        RunAsync(new BsonDocument("$search", new BsonDocument
        {
            { "index", TextIndex },
            { "text", new BsonDocument { { "query", query }, { "path", "Text" } } },
        }), "searchScore", ct, limit);

    // A missing collection or search index gives an empty result (the caller refuses); any other failure,
    // such as a vector of the wrong size after the embedding model changed, is an error and must not look like a refusal.
    private async Task<IReadOnlyList<ScoredChunk>> RunAsync(BsonDocument searchStage, string scoreMeta, CancellationToken ct, int? limit = null)
    {
        var stages = new List<BsonDocument> { searchStage };
        if (limit is { } n) stages.Add(new BsonDocument("$limit", n));
        stages.Add(new BsonDocument("$project", new BsonDocument { { "Source", 1 }, { "Text", 1 }, { "Score", new BsonDocument("$meta", scoreMeta) } }));

        var docs = await Collection.Aggregate<BsonDocument>(stages).ToListAsync(ct);
        return [.. docs.Select(d => new ScoredChunk(
            new KnowledgeChunk(d["_id"].AsString, d["Source"].AsString, d["Text"].AsString), d["Score"].ToDouble()))];
    }
}
