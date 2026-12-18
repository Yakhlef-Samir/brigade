using Brigade.Domain;

namespace Brigade.Tests;

public class AllergenTests
{
    private static readonly Dictionary<string, Ingredient> Ingredients = new()
    {
        ["veal"] = new("veal", "Veal shoulder", 18m, []),
        ["butter"] = new("butter", "Butter", 9m, [Allergen.Milk]),
        ["flour"] = new("flour", "Wheat flour", 1m, [Allergen.Gluten]),
        ["rice"] = new("rice", "Rice", 2m, []),
    };

    [Fact]
    public void ForRecipe_includes_allergens_from_sub_recipes()
    {
        var sauce = new Recipe("sauce", "Blanquette sauce", [new("butter", 0.1m, null), new("flour", 0.1m, null)]);
        var blanquette = new Recipe("blanquette", "Blanquette", [new("veal", 0.2m, null), new("", 1m, "sauce")]);
        var all = new Dictionary<string, Recipe> { ["sauce"] = sauce, ["blanquette"] = blanquette };

        var allergens = AllergenService.ForRecipe(blanquette, all, Ingredients);

        Assert.Contains(Allergen.Milk, allergens);
        Assert.Contains(Allergen.Gluten, allergens);
    }

    [Fact]
    public void ForRecipe_handles_sub_recipe_cycle()
    {
        var a = new Recipe("a", "A", [new("butter", 1m, null), new("", 1m, "b")]);
        var b = new Recipe("b", "B", [new("flour", 1m, null), new("", 1m, "a")]);
        var all = new Dictionary<string, Recipe> { ["a"] = a, ["b"] = b };

        var allergens = AllergenService.ForRecipe(a, all, Ingredients);

        Assert.Equal([Allergen.Gluten, Allergen.Milk], allergens.Order());
    }

    [Fact]
    public void ForRecipe_of_plain_dish_has_no_allergen()
    {
        var plain = new Recipe("rice", "Rice", [new("rice", 0.1m, null)]);

        Assert.Empty(AllergenService.ForRecipe(plain, new Dictionary<string, Recipe>(), Ingredients));
    }

    [Fact]
    public void ForRecipe_with_unknown_ingredient_throws_naming_the_id()
    {
        var dish = new Recipe("dish", "Dish", [new("ghost", 1m, null)]);

        var error = Assert.Throws<KitchenDataException>(() =>
            AllergenService.ForRecipe(dish, new Dictionary<string, Recipe>(), Ingredients));

        Assert.Contains("ghost", error.Message);
    }

    [Fact]
    public void ForRecipe_with_unknown_sub_recipe_throws_naming_the_id()
    {
        var dish = new Recipe("dish", "Dish", [new("", 1m, "ghost-sauce")]);

        var error = Assert.Throws<KitchenDataException>(() =>
            AllergenService.ForRecipe(dish, new Dictionary<string, Recipe>(), Ingredients));

        Assert.Contains("ghost-sauce", error.Message);
    }
}
