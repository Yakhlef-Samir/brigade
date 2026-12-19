using System.Text.Json.Serialization;
using Brigade.Api.Endpoints;
using Brigade.Application;
using Brigade.Application.Menu;
using Brigade.Application.Rag;
using Brigade.Infrastructure.Mongo;
using Brigade.Infrastructure.Rag;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMongoKitchen(builder.Configuration.GetConnectionString("Mongo") ?? MongoSetup.DefaultConnectionString);
builder.Services.AddOllamaModels(
    builder.Configuration["Ollama:Endpoint"] ?? AiSetup.DefaultEndpoint,
    builder.Configuration["Ollama:ChatModel"] ?? AiSetup.DefaultChatModel,
    builder.Configuration["Ollama:EmbeddingModel"] ?? AiSetup.DefaultEmbeddingModel);
builder.Services.AddKnowledge(new RagOptions(QueryPrefix: AiSetup.NomicQueryPrefix));
builder.Services.AddScoped<IQueryHandler<ListMenuQuery, IReadOnlyList<MenuItemDto>>, ListMenuHandler>();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:3100"])
    .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();
app.MapMenuEndpoints();
app.MapChatEndpoints(builder.Configuration["Knowledge:Folder"] ?? FindKnowledgeFolder());
app.Run();

static string FindKnowledgeFolder()
{
    for (var dir = new DirectoryInfo(Directory.GetCurrentDirectory()); dir is not null; dir = dir.Parent)
        if (File.Exists(Path.Combine(dir.FullName, "Brigade.sln"))) return Path.Combine(dir.FullName, "data", "knowledge");
    return Path.Combine(AppContext.BaseDirectory, "knowledge");
}

public partial class Program;
