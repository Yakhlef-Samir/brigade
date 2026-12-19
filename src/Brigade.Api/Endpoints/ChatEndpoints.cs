using Brigade.Application;
using Brigade.Application.Rag;
using Brigade.Infrastructure.Rag;

namespace Brigade.Api.Endpoints;

public record ChatRequest(string? Question);

public static class ChatEndpoints
{
    public static void MapChatEndpoints(this IEndpointRouteBuilder app, string knowledgeFolder)
    {
        app.MapPost("/api/chat", async (ChatRequest? request, IQueryHandler<AskQuestionQuery, RagAnswer> handler, ILogger<Program> logger, CancellationToken ct) =>
        {
            try
            {
                return Results.Ok(await handler.HandleAsync(new AskQuestionQuery(request?.Question ?? ""), ct));
            }
            catch (AssistantUnavailableException e)
            {
                // The cause (Ollama or MongoDB down, wrong embedding size...) goes to the log, never to the client.
                logger.LogError(e.InnerException, "Chef AI is unavailable");
                return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable, title: "The assistant is unavailable");
            }
        });

        app.MapGet("/api/knowledge/{source}", (string source, HttpContext context) =>
        {
            if (KnowledgeFiles.Read(knowledgeFolder, source) is not { } text) return Results.NotFound();
            context.Response.Headers.XContentTypeOptions = "nosniff";
            return Results.Text(text, "text/markdown; charset=utf-8");
        });
    }
}
