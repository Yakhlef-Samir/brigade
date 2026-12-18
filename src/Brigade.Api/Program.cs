using System.Text.Json.Serialization;
using Brigade.Api.Endpoints;
using Brigade.Application;
using Brigade.Application.Menu;
using Brigade.Infrastructure.Mongo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMongoKitchen(builder.Configuration.GetConnectionString("Mongo") ?? MongoSetup.DefaultConnectionString);
builder.Services.AddScoped<IQueryHandler<ListMenuQuery, IReadOnlyList<MenuItemDto>>, ListMenuHandler>();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? ["http://localhost:3100"])
    .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();
app.MapMenuEndpoints();
app.Run();

public partial class Program;
