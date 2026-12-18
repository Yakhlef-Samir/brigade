using Brigade.Domain;
using static Brigade.Domain.Allergen;

namespace Brigade.Infrastructure.Seed;

/// <summary>Builds the fictional dataset. Recipe and supplier names are French (it is a French kitchen); ingredient names stay English. Fully deterministic: same code, same data.</summary>
public static class SeedCatalog
{
    public const int Version = 2;

    private const string Meat = "dupre", Fish = "maree", Farm = "pres", Dry = "epicerie";

    public static SeedData Build()
    {
        // id, name, cost per kg (or per litre), allergens, supplier, stock in kg, reorder threshold
        (string Id, string Name, decimal Cost, Allergen[] Allergens, string Supplier, decimal Stock, decimal Min)[] raw =
        [
            ("veal", "Veal shoulder", 18m, [], Meat, 12m, 8m),
            ("lamb", "Lamb leg", 24m, [], Meat, 4m, 6m),
            ("sea-bass", "Sea bass fillet", 22m, [Allergen.Fish], Fish, 5m, 4m),
            ("shrimp", "Shrimp", 20m, [Crustaceans], Fish, 3m, 3m),
            ("carrot", "Carrot", 1.5m, [], Farm, 15m, 5m),
            ("onion", "Onion", 1.2m, [], Farm, 10m, 4m),
            ("leek", "Leek", 2.5m, [], Farm, 8m, 4m),
            ("potato", "Potato", 1.4m, [], Farm, 25m, 10m),
            ("mushroom", "Button mushroom", 6m, [], Farm, 2m, 3m),
            ("celeriac", "Celeriac", 3m, [Celery], Farm, 6m, 3m),
            ("lemon", "Lemon", 2.5m, [], Farm, 4m, 2m),
            ("butter", "Butter", 9m, [Milk], Farm, 6m, 4m),
            ("parmesan", "Parmesan", 18m, [Milk], Farm, 2m, 1m),
            ("cream", "Heavy cream", 6m, [Milk], Farm, 5m, 3m),
            ("egg-yolk", "Egg yolk", 4m, [Eggs], Farm, 1.5m, 1m),
            ("egg", "Whole egg", 3m, [Eggs], Farm, 4m, 2m),
            ("flour", "Wheat flour", 1m, [Gluten], Dry, 20m, 8m),
            ("rice", "Rice", 2m, [], Dry, 15m, 5m),
            ("sugar", "Sugar", 1.2m, [], Dry, 10m, 4m),
            ("chocolate", "Dark chocolate", 10m, [Soybeans], Dry, 3m, 2m),
            ("walnut", "Walnut", 14m, [Nuts], Dry, 2m, 1m),
            ("mustard", "Dijon mustard", 4m, [Mustard], Dry, 2m, 1m),
            ("white-wine", "White wine", 5m, [Sulphites], Dry, 10m, 4m),
            ("olive-oil", "Olive oil", 8m, [], Dry, 6m, 3m),
            ("thyme", "Fresh thyme", 20m, [], Farm, 0.3m, 0.2m),
        ];

        return new SeedData(
            Version,
            [.. raw.Select(r => new Ingredient(r.Id, r.Name, r.Cost, r.Allergens))],
            Recipes(),
            [
                new Supplier(Meat, "Maison Dupré (meat)"),
                new Supplier(Fish, "Marée du Port (seafood)"),
                new Supplier(Farm, "Ferme des Prés (dairy and vegetables)"),
                new Supplier(Dry, "Épicerie Centrale (dry goods)"),
            ],
            [
                new MenuEntry("blanquette", 16m),
                new MenuEntry("sea-bass-leeks", 19m),
                new MenuEntry("shrimp-remoulade", 12m),
                new MenuEntry("roast-lamb", 21m),
                new MenuEntry("mushroom-risotto", 11m),
                new MenuEntry("chocolate-mousse", 8m),
                new MenuEntry("walnut-tart", 8m),
                new MenuEntry("vegetable-soup", 5m),
            ],
            [.. raw.Select(r => new StockItem(r.Id, r.Stock, r.Min, r.Supplier))]);
    }

    private static List<Recipe> Recipes() =>
    [
        // Sub-recipes
        new("sauce-blanquette", "Sauce blanquette",
            [new("butter", 0.06m, null), new("flour", 0.06m, null), new("cream", 0.1m, null), new("egg-yolk", 0.03m, null), new("white-wine", 0.05m, null)]),
        new("mustard-vinaigrette", "Vinaigrette à la moutarde",
            [new("mustard", 0.02m, null), new("olive-oil", 0.06m, null), new("lemon", 0.02m, null)]),
        // Dishes
        new("blanquette", "Blanquette de veau",
            [new("veal", 0.2m, null), new("carrot", 0.08m, null), new("onion", 0.05m, null), new("mushroom", 0.06m, null), new("rice", 0.08m, null), new("", 1m, "sauce-blanquette")]),
        new("sea-bass-leeks", "Bar aux poireaux braisés",
            [new("sea-bass", 0.18m, null), new("leek", 0.15m, null), new("butter", 0.03m, null), new("lemon", 0.03m, null)]),
        new("shrimp-remoulade", "Crevettes et rémoulade de céleri",
            [new("shrimp", 0.1m, null), new("celeriac", 0.1m, null), new("", 1m, "mustard-vinaigrette")]),
        new("roast-lamb", "Gigot d'agneau rôti aux pommes de terre",
            [new("lamb", 0.2m, null), new("potato", 0.2m, null), new("thyme", 0.002m, null), new("olive-oil", 0.02m, null)]),
        new("mushroom-risotto", "Risotto aux champignons",
            [new("rice", 0.1m, null), new("mushroom", 0.1m, null), new("butter", 0.02m, null), new("parmesan", 0.03m, null), new("white-wine", 0.03m, null)]),
        new("chocolate-mousse", "Mousse au chocolat",
            [new("chocolate", 0.08m, null), new("egg", 0.06m, null), new("sugar", 0.03m, null), new("cream", 0.05m, null)]),
        new("walnut-tart", "Tarte aux noix",
            [new("flour", 0.06m, null), new("butter", 0.04m, null), new("walnut", 0.05m, null), new("sugar", 0.04m, null), new("egg", 0.03m, null)]),
        new("vegetable-soup", "Soupe de légumes du jardin",
            [new("carrot", 0.1m, null), new("leek", 0.1m, null), new("potato", 0.15m, null), new("olive-oil", 0.01m, null)]),
    ];
}
