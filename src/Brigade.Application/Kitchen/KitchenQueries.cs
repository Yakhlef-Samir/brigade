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
        await repository.GetRecipeAsync(query.Id, ct) ?? throw await Catalog.UnknownRecipeAsync(repository, query.Id, ct);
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
        if (query.SellingPrice <= 0m) throw new KitchenDataException("The price must be a positive number.");
        var (recipe, recipes, ingredients) = await Catalog.LoadAsync(repository, query.RecipeId, ct);
        return CostService.FoodCostPercent(recipe, query.SellingPrice, recipes, ingredients);
    }
}

internal static class Catalog
{
    public static async Task<(Recipe Recipe, Dictionary<string, Recipe> Recipes, Dictionary<string, Ingredient> Ingredients)> LoadAsync(
        IKitchenRepository repository, string recipeId, CancellationToken ct)
    {
        var recipes = (await repository.ListRecipesAsync(ct)).ToDictionary(r => r.Id);
        var ingredients = (await repository.ListIngredientsAsync(ct)).ToDictionary(i => i.Id);
        var recipe = recipes.GetValueOrDefault(recipeId) ?? throw UnknownRecipe(recipes.Keys, recipeId);
        return (recipe, recipes, ingredients);
    }

    /// <summary>The message lists the valid ids: an agent has no other way to discover them.</summary>
    public static async Task<KitchenDataException> UnknownRecipeAsync(IKitchenRepository repository, string id, CancellationToken ct) =>
        UnknownRecipe((await repository.ListRecipesAsync(ct)).Select(r => r.Id), id);

    private static KitchenDataException UnknownRecipe(IEnumerable<string> knownIds, string id) =>
        new($"Unknown recipe '{id}'. Known recipes: {string.Join(", ", knownIds.Order())}.");
}
