using Brigade.Infrastructure.Mongo;
using MongoDB.Driver;

namespace Brigade.Infrastructure.Seed;

public static class MongoSeeder
{
    /// <summary>Replaces the content of the kitchen collections with the seed.</summary>
    public static async Task ImportAsync(IMongoDatabase db, SeedData seed, CancellationToken ct = default)
    {
        MongoSetup.RegisterConventions();
        await Replace(db, MongoKitchenRepository.IngredientsCollection, seed.Ingredients, ct);
        await Replace(db, MongoKitchenRepository.RecipesCollection, seed.Recipes, ct);
        await Replace(db, MongoKitchenRepository.SuppliersCollection, seed.Suppliers, ct);
        await Replace(db, MongoKitchenRepository.MenuCollection, seed.Menu, ct);
        await Replace(db, MongoKitchenRepository.StockCollection, seed.Stock, ct);
    }

    private static async Task Replace<T>(IMongoDatabase db, string name, List<T> items, CancellationToken ct)
    {
        await db.DropCollectionAsync(name, ct);
        if (items.Count > 0) await db.GetCollection<T>(name).InsertManyAsync(items, cancellationToken: ct);
    }
}
