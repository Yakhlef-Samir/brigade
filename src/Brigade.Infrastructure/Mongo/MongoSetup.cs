using Brigade.Application;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Driver;

namespace Brigade.Infrastructure.Mongo;

public static class MongoSetup
{
    public const string DatabaseName = "brigade";
    public const string DefaultConnectionString = "mongodb://localhost:27017/?directConnection=true";

    private static readonly object Gate = new();
    private static bool _conventionsRegistered;

    /// <summary>Store enums as strings and tolerate the _id Mongo adds to documents without an Id.</summary>
    public static void RegisterConventions()
    {
        lock (Gate)
        {
            if (_conventionsRegistered) return;
            ConventionRegistry.Register("brigade", new ConventionPack
            {
                new EnumRepresentationConvention(BsonType.String),
                new IgnoreExtraElementsConvention(true),
            }, _ => true);
            _conventionsRegistered = true;
        }
    }

    public static IServiceCollection AddMongoKitchen(this IServiceCollection services, string connectionString)
    {
        RegisterConventions();
        services.AddSingleton<IMongoClient>(_ =>
        {
            var settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5); // fail fast when MongoDB is down
            return new MongoClient(settings);
        });
        services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(DatabaseName));
        services.AddSingleton<IKitchenRepository, MongoKitchenRepository>();
        return services;
    }
}
