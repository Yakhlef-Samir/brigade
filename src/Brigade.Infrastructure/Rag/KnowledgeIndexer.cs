using Brigade.Application.Rag;
using Microsoft.Extensions.AI;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Brigade.Infrastructure.Rag;

public static class KnowledgeIndexer
{
    /// <summary>Replaces the knowledge collection (questions asked while it runs find nothing and are refused) with the chunks of every .md file in the folder, then waits for the search indexes.</summary>
    public static async Task<int> IndexAsync(IMongoDatabase db, IEmbeddingGenerator<string, Embedding<float>> embeddings, string folder, string documentPrefix = "", CancellationToken ct = default)
    {
        var chunks = Directory.GetFiles(folder, "*.md").Order()
            .SelectMany(f => Chunker.Split(Path.GetFileName(f), File.ReadAllText(f))).ToList();
        if (chunks.Count == 0) throw new InvalidOperationException($"No markdown knowledge found in {folder}");

        var vectors = await embeddings.GenerateAsync(chunks.Select(c => documentPrefix + c.Text).ToList(), cancellationToken: ct);
        var documents = chunks.Select((c, i) => new KnowledgeDocument(c.Id, c.Source, c.Text, vectors[i].Vector.ToArray())).ToList();

        await db.DropCollectionAsync(MongoKnowledgeStore.CollectionName, ct);
        var collection = db.GetCollection<KnowledgeDocument>(MongoKnowledgeStore.CollectionName);
        await collection.InsertManyAsync(documents, cancellationToken: ct);

        var vectorIndex = new CreateSearchIndexModel(MongoKnowledgeStore.VectorIndex, SearchIndexType.VectorSearch, new BsonDocument("fields", new BsonArray
        {
            new BsonDocument { { "type", "vector" }, { "path", "Embedding" }, { "numDimensions", documents[0].Embedding.Length }, { "similarity", "cosine" } },
        }));
        var textIndex = new CreateSearchIndexModel(MongoKnowledgeStore.TextIndex, new BsonDocument("mappings", new BsonDocument("dynamic", true)));
        await CreateWithRetryAsync(collection, vectorIndex, ct);
        await CreateWithRetryAsync(collection, textIndex, ct);
        await WaitUntilQueryableAsync(collection, ct);
        return documents.Count;
    }

    // The Atlas local container reports healthy before its search engine is ready; the first create can fail (see wiki/Decisions.md).
    private static async Task CreateWithRetryAsync(IMongoCollection<KnowledgeDocument> collection, CreateSearchIndexModel model, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            try { await collection.SearchIndexes.CreateOneAsync(model, ct); return; }
            catch (MongoException) when (attempt < 12) { await Task.Delay(TimeSpan.FromSeconds(5), ct); }
        }
    }

    private static async Task WaitUntilQueryableAsync(IMongoCollection<KnowledgeDocument> collection, CancellationToken ct)
    {
        var deadline = DateTime.UtcNow.AddMinutes(3);
        while (DateTime.UtcNow < deadline)
        {
            var indexes = await (await collection.SearchIndexes.ListAsync(cancellationToken: ct)).ToListAsync(ct);
            if (indexes.Count == 2 && indexes.All(i => i["queryable"].AsBoolean)) return;
            await Task.Delay(TimeSpan.FromSeconds(1), ct);
        }
        throw new TimeoutException("The search indexes did not become queryable in 3 minutes.");
    }
}
