using Brigade.Domain;

namespace Brigade.Application.Kitchen;

public record GetRecipeQuery(string Id);
public record ListStockQuery;
public record GetAllergensQuery(string RecipeId);
public record GetFoodCostQuery(string RecipeId, decimal SellingPrice);

/// <summary>Handlers throw <see cref="KitchenDataException"/> for an unknown id, so each caller decides how to report it.</summary>
public class GetRecipeHandler(IKitchenRepository repository) : IQueryHandler<GetRecipeQuery, Recipe>
{
    public async Task<Recipe> HandleAsync(GetRecipeQuery query, CancellationToken ct) =>
        await repository.GetRecipeAsync(query.Id, ct) ?? throw new KitchenDataException($"Unknown recipe '{query.Id}'.");
}

public class ListStockHandler(IKitchenRepository repository) : IQueryHandler<ListStockQuery, IReadOnlyList<StockItem>>
{
    public Task<IReadOnlyList<StockItem>> HandleAsync(ListStockQuery query, CancellationToken ct) =>
        repository.ListStockAsync(ct);
}

public class GetAllergensHandler(IKitchenRepository repository) : IQueryHandler<GetAllergensQuery, Allergen[]>
{
    public async Task<Allergen[]> HandleAsync(GetAllergensQuery query, CancellationToken ct)
    {
        var (recipe, recipes, ingredients) = await Catalog.LoadAsync(repository, query.RecipeId, ct);
        return AllergenService.ForRecipe(recipe, recipes, ingredients);
    }
}

public class GetFoodCostHandler(IKitchenRepository repository) : IQueryHandler<GetFoodCostQuery, decimal>
{
    public async Task<decimal> HandleAsync(GetFoodCostQuery query, CancellationToken ct)
    {
        var (recipe, recipes, ingredients) = await Catalog.LoadAsync(repository, query.RecipeId, ct);
        return CostService.FoodCostPercent(recipe, query.SellingPrice, recipes, ingredients);
    }
}

file static class Catalog
{
    public static async Task<(Recipe Recipe, Dictionary<string, Recipe> Recipes, Dictionary<string, Ingredient> Ingredients)> LoadAsync(
        IKitchenRepository repository, string recipeId, CancellationToken ct)
    {
        var recipes = (await repository.ListRecipesAsync(ct)).ToDictionary(r => r.Id);
        var ingredients = (await repository.ListIngredientsAsync(ct)).ToDictionary(i => i.Id);
        var recipe = recipes.GetValueOrDefault(recipeId) ?? throw new KitchenDataException($"Unknown recipe '{recipeId}'.");
        return (recipe, recipes, ingredients);
    }
}
