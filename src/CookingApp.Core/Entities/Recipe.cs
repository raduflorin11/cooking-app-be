namespace CookingApp.Core.Entities;

public sealed class Recipe
{
    // Properties
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public List<string> Instructions { get; set; } = new();
    public TimeSpan PreparationTime { get; set; }
    public TimeSpan CookingTime { get; set; }
    public int Servings { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation Properties 
    public List<Ingredient> Ingredients { get; set; } = new();
    public User? CreatedByUser { get; set; } 
}
