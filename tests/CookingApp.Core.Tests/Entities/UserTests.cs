using CookingApp.Core.Entities;

namespace CookingApp.Core.Tests.Entities;

public class UserTests
{
    [Fact]
    public void User_CanBeCreated_WithValidParameters()
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@test.com",
            PasswordHash = "hashedpassword",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        Assert.NotNull(user);
        Assert.NotNull(user.Recipes);
        Assert.Empty(user.Recipes);
    }

    [Fact]
    public void User_CanAddRecipes_ToRecipes()
    {
        var user = new User();
        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Title = "Test Recipe",
            Description = "This is a test recipe."
        };

        user.Recipes.Add(recipe);

        Assert.Single(user.Recipes);
        Assert.Same(recipe, user.Recipes[0]);
    }
}
