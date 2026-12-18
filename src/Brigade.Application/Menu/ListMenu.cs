using Brigade.Domain;

namespace Brigade.Application.Menu;

public record ListMenuQuery;

public record MenuItemDto(string Id, string Name, decimal FoodCostPercent, IReadOnlyList<Allergen> Allergens);

public class ListMenuHandler(IKitchenRepository repository) : IQueryHandler<ListMenuQuery, IReadOnlyList<MenuItemDto>>
{
    public async Task<IReadOnlyList<MenuItemDto>> HandleAsync(ListMenuQuery query, CancellationToken ct)
    {
        var menu = await repository.ListMenuAsync(ct);
        var recipes = (await repository.ListRecipesAsync(ct)).ToDictionary(r => r.Id);
        var ingredients = (await repository.ListIngredientsAsync(ct)).ToDictionary(i => i.Id);

        return [.. menu.Select(entry =>
        {
            var recipe = KitchenData.Require(recipes, entry.RecipeId, "recipe", "menu");
            return new MenuItemDto(
                recipe.Id,
                recipe.Name,
                Math.Round(CostService.FoodCostPercent(recipe, entry.SellingPrice, recipes, ingredients), 1),
                AllergenService.ForRecipe(recipe, recipes, ingredients));
        })];
    }
}
