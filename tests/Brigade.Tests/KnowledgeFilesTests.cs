using Brigade.Infrastructure.Rag;

namespace Brigade.Tests;

public class KnowledgeFilesTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "brigade-knowledge-" + Guid.NewGuid());

    public KnowledgeFilesTests()
    {
        Directory.CreateDirectory(Path.Combine(_root, "knowledge"));
        File.WriteAllText(Path.Combine(_root, "knowledge", "cooling.md"), "# Cooling");
        File.WriteAllText(Path.Combine(_root, "knowledge", "notes.txt"), "not markdown");
        File.WriteAllText(Path.Combine(_root, "secret.md"), "outside the folder");
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Folder => Path.Combine(_root, "knowledge");

    [Fact]
    public void Read_returns_the_text_of_a_known_markdown_file() =>
        Assert.Equal("# Cooling", KnowledgeFiles.Read(Folder, "cooling.md"));

    [Theory]
    [InlineData("../secret.md")]
    [InlineData("..\\secret.md")]
    [InlineData("sub/cooling.md")]
    [InlineData("/etc/passwd")]
    [InlineData("")]
    [InlineData("notes.txt")]
    [InlineData("missing.md")]
    public void Read_returns_null_for_anything_that_is_not_a_markdown_file_directly_in_the_folder(string source) =>
        Assert.Null(KnowledgeFiles.Read(Folder, source));
}
