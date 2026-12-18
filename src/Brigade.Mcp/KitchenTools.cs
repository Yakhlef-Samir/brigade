using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Brigade.Application;
using Brigade.Application.Kitchen;
using Brigade.Domain;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Brigade.Mcp;

/// <summary>Kitchen data as MCP tools. A bad id comes back as a tool error the agent can read, never as an exception.</summary>
[McpServerToolType]
public class KitchenTools(
    IQueryHandler<GetRecipeQuery, Recipe> getRecipe,
    IQueryHandler<ListStockQuery, IReadOnlyList<StockItem>> listStock,
    IQueryHandler<GetAllergensQuery, Allergen[]> getAllergens,
    IQueryHandler<GetFoodCostQuery, decimal> getFoodCost)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

    [McpServerTool(Name = "get_recipe"), Description("Get a recipe with its ingredient lines. A line with a subRecipeId uses another recipe.")]
    public Task<CallToolResult> GetRecipe([Description("Recipe id, e.g. 'blanquette'")] string id, CancellationToken ct = default) =>
        Run(() => getRecipe.HandleAsync(new GetRecipeQuery(id), ct));

    [McpServerTool(Name = "list_stock"), Description("List the stock: quantity on hand, reorder threshold and supplier for each ingredient.")]
    public Task<CallToolResult> ListStock(CancellationToken ct = default) =>
        Run(() => listStock.HandleAsync(new ListStockQuery(), ct));

    [McpServerTool(Name = "get_allergens"), Description("Get the EU allergens of a dish, including those that come from its sub-recipes.")]
    public Task<CallToolResult> GetAllergens([Description("Recipe id")] string recipeId, CancellationToken ct = default) =>
        Run(() => getAllergens.HandleAsync(new GetAllergensQuery(recipeId), ct));

    [McpServerTool(Name = "get_food_cost"), Description("Get the food cost of a dish as a percentage of its selling price.")]
    public Task<CallToolResult> GetFoodCost([Description("Recipe id")] string recipeId, [Description("Selling price, must be positive")] decimal price, CancellationToken ct = default) =>
        Run(() => getFoodCost.HandleAsync(new GetFoodCostQuery(recipeId, price), ct));

    private static async Task<CallToolResult> Run<T>(Func<Task<T>> query)
    {
        try
        {
            return new CallToolResult { Content = [new TextContentBlock { Text = JsonSerializer.Serialize(await query(), Json) }] };
        }
        catch (KitchenDataException e)
        {
            return new CallToolResult { IsError = true, Content = [new TextContentBlock { Text = e.Message }] };
        }
    }
}
