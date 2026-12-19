using Brigade.Infrastructure.Mongo;
using Brigade.Infrastructure.Rag;
using MongoDB.Driver;

namespace Brigade.Tests;

/// <summary>Needs MongoDB (Atlas local) running: `docker compose up -d`. Each test uses its own throwaway database.</summary>
public class MongoKnowledgeStoreTests : IAsyncLifetime
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "brigade-rag-" + Guid.NewGuid());
    private readonly IMongoClient _client;
    private readonly IMongoDatabase _db;

    public MongoKnowledgeStoreTests()
    {
        MongoSetup.RegisterConventions();
        _client = new MongoClient(MongoSetup.DefaultConnectionString);
        _db = _client.GetDatabase("brigade-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_folder);
    }

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        await _client.DropDatabaseAsync(_db.DatabaseNamespace.DatabaseName);
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task Searching_when_nothing_is_indexed_returns_no_results_instead_of_failing()
    {
        var store = new MongoKnowledgeStore(_db);

        Assert.Empty(await store.VectorSearchAsync(new float[] { 1, 0, 0 }, 3, CancellationToken.None));
        Assert.Empty(await store.TextSearchAsync("blast chilling", 3, CancellationToken.None));
    }

    [Fact]
    public async Task Indexed_knowledge_is_found_by_text_search_and_by_vector_search_and_documents_get_their_prefix()
    {
        File.WriteAllText(Path.Combine(_folder, "blast.md"), "# Cooling\n\n## Blast chilling\nLoad the blast chiller half full.\n");
        File.WriteAllText(Path.Combine(_folder, "hands.md"), "# Hands\n\n## Washing\nWash hands for twenty seconds.\n");
        var embeddings = new FakeEmbeddingGenerator();

        var count = await KnowledgeIndexer.IndexAsync(_db, embeddings, _folder, documentPrefix: "search_document: ");
        var store = new MongoKnowledgeStore(_db);

        Assert.Equal(2, count);
        Assert.All(embeddings.Inputs, input => Assert.StartsWith("search_document: ", input));
        var text = await store.TextSearchAsync("blast chilling", 3, CancellationToken.None);
        Assert.Equal("blast.md", text[0].Chunk.Source);
        var vector = await store.VectorSearchAsync(new float[] { 1, 0, 0 }, 3, CancellationToken.None);
        Assert.Equal(2, vector.Count);
        Assert.True(vector[0].Score > 0.99, $"score {vector[0].Score}");
    }

    [Fact]
    public async Task A_query_with_the_wrong_number_of_dimensions_is_an_error_not_an_empty_result()
    {
        File.WriteAllText(Path.Combine(_folder, "blast.md"), "## Blast chilling\nLoad the blast chiller half full.\n");
        await KnowledgeIndexer.IndexAsync(_db, new FakeEmbeddingGenerator(), _folder);

        await Assert.ThrowsAnyAsync<MongoException>(() =>
            new MongoKnowledgeStore(_db).VectorSearchAsync(new float[] { 1, 0 }, 3, CancellationToken.None));
    }
}
