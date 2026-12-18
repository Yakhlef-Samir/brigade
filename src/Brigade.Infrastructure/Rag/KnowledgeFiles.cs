namespace Brigade.Infrastructure.Rag;

public static class KnowledgeFiles
{
    /// <summary>Text of a markdown file that sits directly in the folder, or null. The name comes from a URL: no path, no other extension.</summary>
    public static string? Read(string folder, string source)
    {
        if (string.IsNullOrEmpty(source) || source != Path.GetFileName(source) || source.Contains('\\') || !source.EndsWith(".md"))
            return null;
        var path = Path.Combine(folder, source);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }
}
