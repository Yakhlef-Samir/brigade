using Brigade.Application.Rag;
using Microsoft.Extensions.AI;

namespace Brigade.Tests;

internal sealed class FakeChatClient(string reply, Exception? fail = null) : IChatClient
{
    public int Calls { get; private set; }
    public string? LastPrompt { get; private set; }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Calls++;
        if (fail is not null) throw fail;
        LastPrompt = string.Join("\n", messages.Select(m => m.Text));
        return Task.FromResult(new ChatResponse(new ChatMessage(ChatRole.Assistant, reply)));
    }

    public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException();

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}

internal sealed class FakeEmbeddingGenerator(Exception? fail = null) : IEmbeddingGenerator<string, Embedding<float>>
{
    public List<string> Inputs { get; } = [];

    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values, EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (fail is not null) throw fail;
        Inputs.AddRange(values);
        return Task.FromResult(new GeneratedEmbeddings<Embedding<float>>(values.Select(_ => new Embedding<float>(new float[] { 1, 0, 0 })).ToList()));
    }

    public object? GetService(Type serviceType, object? serviceKey = null) => null;
    public void Dispose() { }
}

internal sealed class FakeKnowledgeStore : IKnowledgeStore
{
    public List<ScoredChunk> Vector { get; } = [];
    public List<ScoredChunk> Text { get; } = [];
    public Exception? Fail { get; init; }

    public Task<IReadOnlyList<ScoredChunk>> VectorSearchAsync(ReadOnlyMemory<float> embedding, int limit, CancellationToken ct) =>
        Fail is not null ? throw Fail : Task.FromResult<IReadOnlyList<ScoredChunk>>([.. Vector.Take(limit)]);

    public Task<IReadOnlyList<ScoredChunk>> TextSearchAsync(string query, int limit, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ScoredChunk>>([.. Text.Take(limit)]);
}
