using Brigade.Application.Menu;
using Brigade.Domain;

namespace Brigade.Tests;

public class ListMenuHandlerTests
{
    private static ListMenuHandler HandlerFor(FakeKitchenRepository repo) => new(repo);

    [Fact]
    public async Task ListMenu_shows_allergen_from_sub_recipe()
    {
        var repo = new FakeKitchenRepository
        {
            Ingredients =
            {
                ["veal"] = new("veal", "Veal", 18m, []),
                ["butter"] = new("butter", "Butter", 9m, [Allergen.Milk]),
            },
            Recipes =
            {
                ["sauce"] = new("sauce", "Sauce", [new("butter", 0.1m, null)]),
                ["blanquette"] = new("blanquette", "Blanquette", [new("veal", 0.2m, null), new("", 1m, "sauce")]),
            },
            Menu = { new("blanquette", 15m) },
        };

        var menu = await HandlerFor(repo).HandleAsync(new ListMenuQuery(), CancellationToken.None);

        var item = Assert.Single(menu);
        Assert.Equal("Blanquette", item.Name);
        Assert.Contains(Allergen.Milk, item.Allergens);
    }

    [Fact]
    public async Task ListMenu_returns_food_cost_percent_rounded_to_one_decimal()
    {
        var repo = new FakeKitchenRepository
        {
            Ingredients = { ["rice"] = new("rice", "Rice", 2m, []) },
            Recipes = { ["dish"] = new("dish", "Dish", [new("rice", 1.4m, null)]) },
            Menu = { new("dish", 10m) },
        };

        var menu = await HandlerFor(repo).HandleAsync(new ListMenuQuery(), CancellationToken.None);

        Assert.Equal(28.0m, Assert.Single(menu).FoodCostPercent);
    }

    [Fact]
    public async Task ListMenu_on_empty_menu_returns_empty_list()
    {
        var menu = await HandlerFor(new FakeKitchenRepository()).HandleAsync(new ListMenuQuery(), CancellationToken.None);

        Assert.Empty(menu);
    }

    [Fact]
    public async Task ListMenu_with_entry_for_unknown_recipe_throws_naming_the_id()
    {
        var repo = new FakeKitchenRepository { Menu = { new("ghost-dish", 10m) } };

        var error = await Assert.ThrowsAsync<KitchenDataException>(() =>
            HandlerFor(repo).HandleAsync(new ListMenuQuery(), CancellationToken.None));

        Assert.Contains("ghost-dish", error.Message);
    }
}
