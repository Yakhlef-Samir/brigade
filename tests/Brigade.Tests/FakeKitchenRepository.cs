using Brigade.Application;
using Brigade.Domain;

namespace Brigade.Tests;

internal sealed class FakeKitchenRepository : IKitchenRepository
{
    public Dictionary<string, Recipe> Recipes { get; } = [];
    public Dictionary<string, Ingredient> Ingredients { get; } = [];
    public List<MenuEntry> Menu { get; } = [];
    public List<StockItem> Stock { get; } = [];

    public Task<Recipe?> GetRecipeAsync(string id, CancellationToken ct = default) =>
        Task.FromResult(Recipes.GetValueOrDefault(id));

    public Task<IReadOnlyList<MenuEntry>> ListMenuAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<MenuEntry>>(Menu);

    public Task<IReadOnlyList<StockItem>> ListStockAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<StockItem>>(Stock);

    public Task<IReadOnlyList<Recipe>> ListRecipesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Recipe>>([.. Recipes.Values]);

    public Task<IReadOnlyList<Ingredient>> ListIngredientsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<Ingredient>>([.. Ingredients.Values]);
}
