namespace CookingApp.Core.Entities;

public sealed class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = null!;

    // Foreign Key
    public Guid? RecipeId { get; set; }
    public Recipe? Recipe { get; set; } 
}
