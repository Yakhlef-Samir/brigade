using Brigade.Application;
using Brigade.Application.Kitchen;
using Brigade.Domain;
using Brigade.Infrastructure.Mongo;
using Brigade.Mcp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);
// stdout carries the MCP protocol: logs must go to stderr.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

builder.Services.AddMongoKitchen(builder.Configuration.GetConnectionString("Mongo") ?? MongoSetup.DefaultConnectionString);
builder.Services.AddTransient<IQueryHandler<GetRecipeQuery, Recipe>, GetRecipeHandler>();
builder.Services.AddTransient<IQueryHandler<ListStockQuery, IReadOnlyList<StockItem>>, ListStockHandler>();
builder.Services.AddTransient<IQueryHandler<GetAllergensQuery, Allergen[]>, GetAllergensHandler>();
builder.Services.AddTransient<IQueryHandler<GetFoodCostQuery, decimal>, GetFoodCostHandler>();
builder.Services.AddMcpServer().WithStdioServerTransport().WithTools<KitchenTools>();

await builder.Build().RunAsync();
