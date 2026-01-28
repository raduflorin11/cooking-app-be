using CookingApp.Core.Entities;

namespace CookingApp.Core.Tests.Entities;

public class RecipeTests
{
    [Fact]
    public void Recipe_CanBeCreated_WithValidParameters()
    {
        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Title = "Test Recipe",
            Description = "This is a test recipe.",
            Instructions = new List<string> { "Step 1", "Step 2" },
            PreparationTime = TimeSpan.FromMinutes(15),
            CookingTime = TimeSpan.FromMinutes(30),
            Servings = 4,
            CreatedByUserId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        Assert.NotNull(recipe);
        Assert.NotNull(recipe.Instructions);
        Assert.Equal(2, recipe.Instructions.Count);
        Assert.NotNull(recipe.Ingredients);
        Assert.Empty(recipe.Ingredients);
    }

    [Fact]
    public void Recipe_CanAddIngredients_ToIngredients()
    {
        var recipe = new Recipe();
        var ingredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Sugar",
            Quantity = 100,
            Unit = "grams"
        };
        recipe.Ingredients.Add(ingredient);
        Assert.Single(recipe.Ingredients);
        Assert.Same(ingredient, recipe.Ingredients[0]);
    }

    [Fact]
    public void Recipe_CanAccess_UserProperty()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser"
        };

        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Title = "Test Recipe",
            Description = "This is a test recipe.",
            Instructions = new List<string> { "Step 1", "Step 2" },
            PreparationTime = TimeSpan.FromMinutes(15),
            CookingTime = TimeSpan.FromMinutes(30),
            Servings = 4,
            CreatedByUserId = user.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUser = user
        };

        Assert.NotNull(recipe.CreatedByUser);
        Assert.Equal("testuser", recipe.CreatedByUser.Username);
    }
}
