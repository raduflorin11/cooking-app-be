namespace CookingApp.Core.Entities;
public sealed class User
{
    // Properties
    public Guid Id { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation property for related recipes
    public List<Recipe> Recipes { get; set; } = new();
}
