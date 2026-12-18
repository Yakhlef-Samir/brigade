using Brigade.Application.Menu;
using Brigade.Domain;
using Brigade.Infrastructure.Seed;

namespace Brigade.Tests;

public class SeedDataTests
{
    private static readonly SeedData Seed = SeedCatalog.Build();

    [Fact]
    public void Every_reference_in_the_seed_resolves()
    {
        var ingredients = Seed.Ingredients.Select(i => i.Id).ToHashSet();
        var recipes = Seed.Recipes.Select(r => r.Id).ToHashSet();
        var suppliers = Seed.Suppliers.Select(s => s.Id).ToHashSet();

        foreach (var line in Seed.Recipes.SelectMany(r => r.Lines))
        {
            if (line.SubRecipeId is { } sub) Assert.Contains(sub, recipes);
            else Assert.Contains(line.IngredientId, ingredients);
        }
        Assert.All(Seed.Menu, m => Assert.Contains(m.RecipeId, recipes));
        Assert.All(Seed.Stock, s =>
        {
            Assert.Contains(s.IngredientId, ingredients);
            Assert.Contains(s.SupplierId, suppliers);
        });
    }

    [Fact]
    public void Ids_are_unique()
    {
        Assert.Equal(Seed.Ingredients.Count, Seed.Ingredients.Select(i => i.Id).Distinct().Count());
        Assert.Equal(Seed.Recipes.Count, Seed.Recipes.Select(r => r.Id).Distinct().Count());
    }

    [Fact]
    public async Task Menu_shows_blanquette_with_milk_and_gluten_from_its_sauce()
    {
        var repo = new FakeKitchenRepository();
        Seed.Recipes.ForEach(r => repo.Recipes[r.Id] = r);
        Seed.Ingredients.ForEach(i => repo.Ingredients[i.Id] = i);
        repo.Menu.AddRange(Seed.Menu);

        var menu = await new ListMenuHandler(repo).HandleAsync(new ListMenuQuery(), CancellationToken.None);

        var blanquette = Assert.Single(menu, m => m.Name == "Blanquette de veau");
        Assert.Contains(Allergen.Milk, blanquette.Allergens);
        Assert.Contains(Allergen.Gluten, blanquette.Allergens);
    }

    [Fact]
    public void Food_cost_of_every_dish_is_realistic()
    {
        var recipes = Seed.Recipes.ToDictionary(r => r.Id);
        var ingredients = Seed.Ingredients.ToDictionary(i => i.Id);

        Assert.All(Seed.Menu, m =>
        {
            var percent = CostService.FoodCostPercent(recipes[m.RecipeId], m.SellingPrice, recipes, ingredients);
            Assert.InRange(percent, 10m, 45m);
        });
    }
}
