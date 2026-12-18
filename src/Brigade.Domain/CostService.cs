namespace Brigade.Domain;

public static class CostService
{
    public static decimal FoodCostPercent(
        Recipe recipe,
        decimal sellingPrice,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients) =>
        Cost(recipe, all, ingredients, []) / sellingPrice * 100m;

    private static decimal Cost(
        Recipe recipe,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients,
        HashSet<string> path)
    {
        if (!path.Add(recipe.Id)) return 0m; // cycle: do not count the same recipe twice on one path
        var total = 0m;
        foreach (var line in recipe.Lines)
            total += line.SubRecipeId is { } subId
                ? line.Quantity * Cost(all[subId], all, ingredients, path)
                : line.Quantity * ingredients[line.IngredientId].UnitCost;
        path.Remove(recipe.Id);
        return total;
    }
}
