using Brigade.Domain;

namespace Brigade.Infrastructure.Seed;

/// <summary>Fictional kitchen data. Bump <see cref="Version"/> when SeedCatalog changes.</summary>
public record SeedData(
    int Version,
    List<Ingredient> Ingredients,
    List<Recipe> Recipes,
    List<Supplier> Suppliers,
    List<MenuEntry> Menu,
    List<StockItem> Stock);
