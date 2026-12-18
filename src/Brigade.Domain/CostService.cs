namespace Brigade.Domain;

public static class CostService
{
    public static decimal FoodCostPercent(
        Recipe recipe,
        decimal sellingPrice,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients) =>
        sellingPrice > 0m
            ? Cost(recipe, all, ingredients, []) / sellingPrice * 100m
            : throw new KitchenDataException($"'{recipe.Id}' has a non-positive selling price.");

    private static decimal Cost(
        Recipe recipe,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients,
        HashSet<string> path)
    {
        if (!path.Add(recipe.Id)) throw new KitchenDataException($"Sub-recipe cycle through '{recipe.Id}'.");
        var total = 0m;
        foreach (var line in recipe.Lines)
            total += line.SubRecipeId is { } subId
                ? line.Quantity * Cost(KitchenData.Require(all, subId, "sub-recipe", recipe.Id), all, ingredients, path)
                : line.Quantity * KitchenData.Require(ingredients, line.IngredientId, "ingredient", recipe.Id).UnitCost;
        path.Remove(recipe.Id);
        return total;
    }
}
