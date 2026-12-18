namespace Brigade.Application.Rag;

public static class Chunker
{
    /// <summary>One chunk per "## " section (heading kept with its text); a long section is cut at paragraph breaks.</summary>
    public static IReadOnlyList<KnowledgeChunk> Split(string source, string markdown, int maxChars = 700)
    {
        var pieces = new List<string>();
        foreach (var section in SplitSections(markdown).Where(HasBody))
        {
            var current = "";
            foreach (var paragraph in section.Split("\n\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (current.Length > 0 && current.Length + 2 + paragraph.Length > maxChars)
                {
                    pieces.Add(current);
                    current = "";
                }
                current += (current.Length > 0 ? "\n\n" : "") + paragraph;
            }
            if (current.Length > 0) pieces.Add(current);
        }
        return [.. pieces.Select((text, i) => new KnowledgeChunk($"{source}#{i}", source, text))];
    }

    private static bool HasBody(string section) =>
        section.Split('\n').Any(l => l.Trim().Length > 0 && !l.StartsWith("# "));

    private static IEnumerable<string> SplitSections(string markdown)
    {
        var section = new List<string>();
        foreach (var line in markdown.ReplaceLineEndings("\n").Split('\n'))
        {
            if (line.StartsWith("## ") && section.Count > 0)
            {
                yield return string.Join("\n", section).Trim();
                section.Clear();
            }
            section.Add(line);
        }
        var last = string.Join("\n", section).Trim();
        if (last.Length > 0) yield return last;
    }
}
