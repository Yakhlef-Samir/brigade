using Brigade.Application.Rag;
using Microsoft.Extensions.AI;

namespace Brigade.Tests;

internal sealed class FakeChatClient(string reply) : IChatClient
{
    public int Calls { get; private set; }
    public string? LastPrompt { get; private set; }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Calls++;
        LastPrompt = string.Join("\n", messages.Select(m => m.Text));
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, reply)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}

internal sealed class FakeEmbeddingGenerator : IEmbeddingGenerator<string, Embedding<float>>
{
    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new GeneratedEmbeddings<Embedding<float>>(values.Select(_ => new Embedding<float>(new float[] { 1, 0, 0 })).ToList()));

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}

internal sealed class FakeKnowledgeStore : IKnowledgeStore
{
    public List<ScoredChunk> Vector { get; } = [];
    public List<ScoredChunk> Text { get; } = [];

    public Task<IReadOnlyList<ScoredChunk>> VectorSearchAsync(ReadOnlyMemory<float> embedding, int limit, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ScoredChunk>>([.. Vector.Take(limit)]);

    public Task<IReadOnlyList<ScoredChunk>> TextSearchAsync(string query, int limit, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ScoredChunk>>([.. Text.Take(limit)]);
}
