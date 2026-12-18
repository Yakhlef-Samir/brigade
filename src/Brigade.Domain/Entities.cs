namespace Brigade.Domain;

public record Ingredient(string Id, string Name, decimal UnitCost, IReadOnlyList<Allergen> Allergens);

/// <summary>A line is either an ingredient (SubRecipeId null) or a sub-recipe used Quantity times.</summary>
public record RecipeLine(string IngredientId, decimal Quantity, string? SubRecipeId);

public record Recipe(string Id, string Name, IReadOnlyList<RecipeLine> Lines);

public record Supplier(string Id, string Name);

public record StockItem(string IngredientId, decimal Quantity, decimal ReorderThreshold, string SupplierId);

public record MenuEntry(string RecipeId, decimal SellingPrice);
