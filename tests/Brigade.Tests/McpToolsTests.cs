using System.Text.Json;
using Brigade.Application.Kitchen;
using Brigade.Domain;
using Brigade.Mcp;
using ModelContextProtocol.Protocol;

namespace Brigade.Tests;

public class McpToolsTests
{
    private static readonly Ingredient Butter = new("butter", "Butter", 9m, [Allergen.Milk]);
    private static readonly Ingredient Flour = new("flour", "Flour", 1m, [Allergen.Gluten]);
    private static readonly Ingredient Veal = new("veal", "Veal", 18m, []);
    private static readonly Recipe Sauce = new("sauce", "Sauce", [new("butter", 0.1m, null), new("flour", 0.1m, null)]);
    private static readonly Recipe Blanquette = new("blanquette", "Blanquette", [new("veal", 0.2m, null), new("", 1m, "sauce")]);

    private static KitchenTools ToolsFor(FakeKitchenRepository repo) => new(
        new GetRecipeHandler(repo), new ListStockHandler(repo), new GetAllergensHandler(repo), new GetFoodCostHandler(repo));

    private static FakeKitchenRepository Kitchen()
    {
        var repo = new FakeKitchenRepository();
        foreach (var i in new[] { Butter, Flour, Veal }) repo.Ingredients[i.Id] = i;
        foreach (var r in new[] { Sauce, Blanquette }) repo.Recipes[r.Id] = r;
        repo.Stock.Add(new StockItem("veal", 12m, 8m, "dupre"));
        return repo;
    }

    private static string Text(CallToolResult result) => ((TextContentBlock)Assert.Single(result.Content)).Text;

    [Fact]
    public async Task get_allergens_tool_matches_domain_service()
    {
        var result = await ToolsFor(Kitchen()).GetAllergens("blanquette");

        var expected = AllergenService.ForRecipe(Blanquette, new Dictionary<string, Recipe> { ["sauce"] = Sauce }, new Dictionary<string, Ingredient> { ["butter"] = Butter, ["flour"] = Flour, ["veal"] = Veal });
        Assert.NotEqual(true, result.IsError);
        Assert.Equal(expected.Select(a => a.ToString()), JsonSerializer.Deserialize<string[]>(Text(result)));
        Assert.Contains("Milk", Text(result));
        Assert.Contains("Gluten", Text(result));
    }

    [Fact]
    public async Task get_recipe_unknown_id_returns_error_not_exception()
    {
        var result = await ToolsFor(Kitchen()).GetRecipe("ghost");

        Assert.True(result.IsError);
        Assert.Contains("ghost", Text(result));
    }

    [Fact]
    public async Task unknown_recipe_error_lists_the_valid_ids_so_an_agent_can_recover()
    {
        var tools = ToolsFor(Kitchen());

        foreach (var result in new[] { await tools.GetRecipe("ghost"), await tools.GetAllergens("ghost"), await tools.GetFoodCost("ghost", 10m) })
        {
            Assert.True(result.IsError);
            Assert.Contains("blanquette", Text(result));
            Assert.Contains("sauce", Text(result));
        }
    }

    [Fact]
    public async Task get_recipe_returns_the_recipe()
    {
        var result = await ToolsFor(Kitchen()).GetRecipe("blanquette");

        Assert.NotEqual(true, result.IsError);
        Assert.Contains("Blanquette", Text(result));
    }

    [Fact]
    public async Task get_allergens_unknown_recipe_returns_error()
    {
        var result = await ToolsFor(Kitchen()).GetAllergens("ghost");

        Assert.True(result.IsError);
        Assert.Contains("ghost", Text(result));
    }

    [Fact]
    public async Task list_stock_returns_the_stock_items()
    {
        var result = await ToolsFor(Kitchen()).ListStock();

        Assert.NotEqual(true, result.IsError);
        Assert.Contains("veal", Text(result));
    }

    [Fact]
    public async Task get_food_cost_tool_matches_domain_service()
    {
        var result = await ToolsFor(Kitchen()).GetFoodCost("blanquette", 16m);

        var expected = CostService.FoodCostPercent(Blanquette, 16m, new Dictionary<string, Recipe> { ["sauce"] = Sauce }, new Dictionary<string, Ingredient> { ["butter"] = Butter, ["flour"] = Flour, ["veal"] = Veal });
        Assert.NotEqual(true, result.IsError);
        Assert.Equal(expected, JsonSerializer.Deserialize<decimal>(Text(result)));
    }

    [Fact]
    public async Task get_food_cost_with_non_positive_price_returns_error()
    {
        var result = await ToolsFor(Kitchen()).GetFoodCost("blanquette", 0m);

        Assert.True(result.IsError);
    }
}
