namespace Brigade.Domain;

public static class AllergenService
{
    public static Allergen[] ForRecipe(
        Recipe recipe,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients)
    {
        var found = new HashSet<Allergen>();
        Walk(recipe, all, ingredients, new HashSet<string>(), found);
        return [.. found.Order()];
    }

    private static void Walk(
        Recipe recipe,
        IReadOnlyDictionary<string, Recipe> all,
        IReadOnlyDictionary<string, Ingredient> ingredients,
        HashSet<string> visited,
        HashSet<Allergen> found)
    {
        if (!visited.Add(recipe.Id)) return;
        foreach (var line in recipe.Lines)
        {
            if (line.SubRecipeId is { } subId) Walk(KitchenData.Require(all, subId, "sub-recipe", recipe.Id), all, ingredients, visited, found);
            else found.UnionWith(KitchenData.Require(ingredients, line.IngredientId, "ingredient", recipe.Id).Allergens);
        }
    }
}
