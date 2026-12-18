using Brigade.Application;
using Brigade.Application.Rag;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using OllamaSharp;

namespace Brigade.Infrastructure.Rag;

public static class AiSetup
{
    public const string DefaultEndpoint = "http://localhost:11434";
    public const string DefaultChatModel = "llama3.2:3b";
    public const string DefaultEmbeddingModel = "nomic-embed-text";

    /// <summary>Local models through Ollama. Anything that implements IChatClient can replace it: nothing else knows Ollama.</summary>
    public static IServiceCollection AddOllamaModels(this IServiceCollection services, string endpoint, string chatModel, string embeddingModel)
    {
        services.AddSingleton<IChatClient>(_ => new OllamaApiClient(new Uri(endpoint), chatModel));
        services.AddSingleton<IEmbeddingGenerator<string, Embedding<float>>>(_ => new OllamaApiClient(new Uri(endpoint), embeddingModel));
        return services;
    }

    public static IServiceCollection AddKnowledge(this IServiceCollection services)
    {
        services.AddSingleton<IKnowledgeStore, MongoKnowledgeStore>();
        services.AddSingleton<KnowledgeBase>();
        services.AddSingleton(new RagOptions());
        services.AddTransient<IQueryHandler<AskQuestionQuery, RagAnswer>, AskQuestionHandler>();
        return services;
    }
}
