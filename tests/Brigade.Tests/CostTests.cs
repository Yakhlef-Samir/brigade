using Brigade.Domain;

namespace Brigade.Tests;

public class CostTests
{
    private static readonly Dictionary<string, Ingredient> Ingredients = new()
    {
        ["veal"] = new("veal", "Veal shoulder", 18m, []),
        ["butter"] = new("butter", "Butter", 9m, [Allergen.Milk]),
    };

    [Fact]
    public void FoodCostPercent_returns_cost_over_price()
    {
        var dish = new Recipe("dish", "Dish", [new("veal", 0.2m, null), new("butter", 0.1m, null)]);

        var percent = CostService.FoodCostPercent(dish, 10m, new Dictionary<string, Recipe>(), Ingredients);

        Assert.Equal(45m, percent); // cost 3.60 + 0.90 = 4.50 for a price of 10.00
    }

    [Fact]
    public void FoodCostPercent_includes_sub_recipe_cost()
    {
        var sauce = new Recipe("sauce", "Sauce", [new("butter", 0.1m, null)]);
        var dish = new Recipe("dish", "Dish", [new("veal", 0.1m, null), new("", 2m, "sauce")]);
        var all = new Dictionary<string, Recipe> { ["sauce"] = sauce, ["dish"] = dish };

        var percent = CostService.FoodCostPercent(dish, 10m, all, Ingredients);

        Assert.Equal(36m, percent); // 1.80 + 2 * 0.90 = 3.60
    }

    [Fact]
    public void FoodCostPercent_handles_sub_recipe_cycle()
    {
        var a = new Recipe("a", "A", [new("butter", 1m, null), new("", 1m, "a")]);
        var all = new Dictionary<string, Recipe> { ["a"] = a };

        Assert.Equal(90m, CostService.FoodCostPercent(a, 10m, all, Ingredients));
    }
}
