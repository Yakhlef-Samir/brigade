using Brigade.Application;
using Brigade.Domain;
using MongoDB.Driver;

namespace Brigade.Infrastructure.Mongo;

public class MongoKitchenRepository(IMongoDatabase db) : IKitchenRepository
{
    public const string IngredientsCollection = "ingredients";
    public const string RecipesCollection = "recipes";
    public const string SuppliersCollection = "suppliers";
    public const string MenuCollection = "menu";
    public const string StockCollection = "stock";

    public async Task<Recipe?> GetRecipeAsync(string id, CancellationToken ct = default) =>
        await db.GetCollection<Recipe>(RecipesCollection).Find(r => r.Id == id).FirstOrDefaultAsync(ct);

    public async Task<IReadOnlyList<MenuEntry>> ListMenuAsync(CancellationToken ct = default) =>
        await db.GetCollection<MenuEntry>(MenuCollection).Find(FilterDefinition<MenuEntry>.Empty).ToListAsync(ct);

    public async Task<IReadOnlyList<StockItem>> ListStockAsync(CancellationToken ct = default) =>
        await db.GetCollection<StockItem>(StockCollection).Find(FilterDefinition<StockItem>.Empty).ToListAsync(ct);

    public async Task<IReadOnlyList<Recipe>> ListRecipesAsync(CancellationToken ct = default) =>
        await db.GetCollection<Recipe>(RecipesCollection).Find(FilterDefinition<Recipe>.Empty).ToListAsync(ct);

    public async Task<IReadOnlyList<Ingredient>> ListIngredientsAsync(CancellationToken ct = default) =>
        await db.GetCollection<Ingredient>(IngredientsCollection).Find(FilterDefinition<Ingredient>.Empty).ToListAsync(ct);
}
