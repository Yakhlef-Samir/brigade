using System.Text.Json;
using System.Text.Json.Serialization;
using Brigade.Infrastructure.Mongo;
using Brigade.Infrastructure.Seed;
using Brigade.Infrastructure.Rag;
using MongoDB.Driver;
using OllamaSharp;

// Usage:
//   dotnet run --project tools/SeedGenerator            writes data/seed/seed-v<N>.json
//   dotnet run --project tools/SeedGenerator -- import  loads that file into MongoDB (BRIGADE_MONGO overrides the connection string)
//   dotnet run --project tools/SeedGenerator -- index-knowledge  embeds data/knowledge/*.md with Ollama and indexes it in MongoDB
var options = new JsonSerializerOptions { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
var root = FindRoot();
var path = Path.Combine(root, "data", "seed", $"seed-v{SeedCatalog.Version}.json");

if (args.Contains("import"))
{
    var seed = JsonSerializer.Deserialize<SeedData>(File.ReadAllText(path), options)!;
    var connection = Environment.GetEnvironmentVariable("BRIGADE_MONGO") ?? MongoSetup.DefaultConnectionString;
    var db = new MongoClient(connection).GetDatabase(MongoSetup.DatabaseName);
    await MongoSeeder.ImportAsync(db, seed);
    Console.WriteLine($"Imported seed v{seed.Version}: {seed.Recipes.Count} recipes, {seed.Ingredients.Count} ingredients, {seed.Menu.Count} menu items.");
}
else if (args.Contains("index-knowledge"))
{
    var connection = Environment.GetEnvironmentVariable("BRIGADE_MONGO") ?? MongoSetup.DefaultConnectionString;
    var endpoint = Environment.GetEnvironmentVariable("BRIGADE_OLLAMA") ?? AiSetup.DefaultEndpoint;
    var db = new MongoClient(connection).GetDatabase(MongoSetup.DatabaseName);
    var count = await KnowledgeIndexer.IndexAsync(db, new OllamaApiClient(new Uri(endpoint), AiSetup.DefaultEmbeddingModel), Path.Combine(root, "data", "knowledge"), AiSetup.NomicDocumentPrefix);
    Console.WriteLine($"Indexed {count} knowledge chunks.");
}
else
{
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllText(path, JsonSerializer.Serialize(SeedCatalog.Build(), options));
    Console.WriteLine($"Wrote {path}");
}

static string FindRoot()
{
    var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
    while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "Brigade.sln"))) dir = dir.Parent;
    return dir?.FullName ?? throw new InvalidOperationException("Run from inside the repository");
}
