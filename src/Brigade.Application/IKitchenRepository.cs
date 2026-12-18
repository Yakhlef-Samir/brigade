using Brigade.Domain;

namespace Brigade.Application;

public interface IKitchenRepository
{
    Task<Recipe?> GetRecipeAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<MenuEntry>> ListMenuAsync(CancellationToken ct = default);
    Task<IReadOnlyList<StockItem>> ListStockAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Recipe>> ListRecipesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Ingredient>> ListIngredientsAsync(CancellationToken ct = default);
}
