using Brigade.Application;
using Brigade.Application.Rag;
using Brigade.Infrastructure.Rag;

namespace Brigade.Api.Endpoints;

public record ChatRequest(string Question);

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder app, string knowledgeFolder)
    {
        app.MapPost("/api/chat", async (ChatRequest request, IQueryHandler<AskQuestionQuery, RagAnswer> handler, CancellationToken ct) =>
            Results.Ok(await handler.HandleAsync(new AskQuestionQuery(request.Question ?? ""), ct)));

        app.MapGet("/api/knowledge/{source}", (string source) =>
            KnowledgeFiles.Read(knowledgeFolder, source) is { } text
                ? Results.Text(text, "text/markdown; charset=utf-8")
                : Results.NotFound());
    }
}
