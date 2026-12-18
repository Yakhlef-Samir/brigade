using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Brigade.Application.Rag;

public record AskQuestionQuery(string Question);
public record Citation(string Source, string Excerpt);
public record RagAnswer(string Text, IReadOnlyList<Citation> Citations, bool Refused);

/// <param name="RelevanceThreshold">Best vector score (0 to 1) below which the question is treated as off-topic. Tune it with the evaluations.</param>
public record RagOptions(double RelevanceThreshold = 0.75, int ChunksToRetrieve = 4);

public partial class AskQuestionHandler(KnowledgeBase knowledge, IChatClient chat, RagOptions options)
    : IQueryHandler<AskQuestionQuery, RagAnswer>
{
    public const string NotInSources = "NOT_IN_SOURCES";

    private static readonly RagAnswer Refusal = new(
        "I can only answer questions about kitchen hygiene and allergens, and I found nothing relevant in the rulebook.", [], true);

    private const string SystemPrompt =
        "You are the food-safety assistant of a professional kitchen. Answer ONLY from the numbered sources. " +
        "Cite the sources you use as [1], [2]. Be short and precise. " +
        $"If the sources do not answer the question, reply with exactly {NotInSources} and nothing else.";

    public async Task<RagAnswer> HandleAsync(AskQuestionQuery query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query.Question)) return Refusal;

        var found = await knowledge.SearchAsync(query.Question, options.ChunksToRetrieve, ct);
        if (found.Chunks.Count == 0 || found.BestVectorScore < options.RelevanceThreshold) return Refusal;

        var sources = string.Join("\n\n", found.Chunks.Select((c, i) => $"[{i + 1}] ({c.Source})\n{c.Text}"));
        var response = await chat.GetResponseAsync(
            [new ChatMessage(ChatRole.System, SystemPrompt), new ChatMessage(ChatRole.User, $"Sources:\n{sources}\n\nQuestion: {query.Question}")],
            cancellationToken: ct);
        var text = response.Text.Trim();
        if (text.Length == 0 || text.Contains(NotInSources)) return Refusal;

        var cited = CitationMarker().Matches(text)
            .Select(m => int.Parse(m.Groups[1].Value)).Where(n => n >= 1 && n <= found.Chunks.Count).Distinct().ToList();
        if (cited.Count == 0) cited = [1]; // the model answered without a marker: the best source is what it was given first

        var citations = cited.Select(n => found.Chunks[n - 1]).DistinctBy(c => c.Source).Select(c => new Citation(c.Source, Excerpt(c.Text)));
        return new RagAnswer(text, [.. citations], false);
    }

    /// <summary>Plain text, heading marks removed, about two lines.</summary>
    private static string Excerpt(string chunk)
    {
        var plain = string.Join(' ', chunk.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(l => l.TrimStart('#', ' ')));
        return plain.Length <= 200 ? plain : plain[..200].TrimEnd() + "…";
    }

    [GeneratedRegex(@"\[(\d{1,2})\]")]
    private static partial Regex CitationMarker();
}
