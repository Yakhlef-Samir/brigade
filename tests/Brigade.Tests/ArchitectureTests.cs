using System.Xml.Linq;

namespace Brigade.Tests;

public class ArchitectureTests
{
    private static readonly string Root = FindRoot();

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Brigade.sln"))) dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("Brigade.sln not found");
    }

    private static string[] References(string project)
    {
        var path = Path.Combine(Root, "src", $"Brigade.{project}", $"Brigade.{project}.csproj");
        Assert.True(File.Exists(path), $"Missing project {project}");
        return XDocument.Load(path).Descendants("ProjectReference")
            .Select(r => Path.GetFileNameWithoutExtension(((string)r.Attribute("Include")!).Replace('\\', '/')).Replace("Brigade.", ""))
            .Order().ToArray();
    }

    [Fact]
    public void Domain_references_nothing() => Assert.Empty(References("Domain"));

    [Fact]
    public void Application_references_only_Domain() => Assert.Equal(["Domain"], References("Application"));

    [Fact]
    public void Infrastructure_references_only_Application_and_Domain() =>
        Assert.All(References("Infrastructure"), r => Assert.Contains(r, new[] { "Application", "Domain" }));

    [Theory]
    [InlineData("Api")]
    [InlineData("Mcp")]
    public void Entry_points_do_not_reference_Domain_directly(string project) =>
        Assert.DoesNotContain("Domain", References(project));

    [Fact]
    public void Old_Data_and_Ai_projects_are_gone() =>
        Assert.All(new[] { "Data", "Ai" }, p =>
            Assert.False(Directory.Exists(Path.Combine(Root, "src", $"Brigade.{p}")), $"Brigade.{p} still exists"));
}
