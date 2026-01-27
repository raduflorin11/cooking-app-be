
using CookingApp.Core.Entities;

namespace CookingApp.Core.Tests.Entities;

public class IngredientTests
{
    [Fact]
    public void Ingredient_CanBeCreated_WithValidParameters()
    {
        var ingredient = new Ingredient
        {
            Id = Guid.NewGuid(),
            Name = "Flour",
            Quantity = 200,
            Unit = "grams",
            RecipeId = Guid.NewGuid()
        };
        Assert.NotNull(ingredient);
        Assert.Equal("Flour", ingredient.Name);
        Assert.Equal(200, ingredient.Quantity);
        Assert.Equal("grams", ingredient.Unit);
        Assert.NotNull(ingredient.RecipeId);
    }

    [Fact]
    public void Ingredient_ShouldHave_RecipeProperty()
    {
        var ingredient = new Ingredient();
        Assert.Null(ingredient.Recipe);
        var recipe = new Recipe { Id = Guid.NewGuid(), Title = "Pancakes" };
        ingredient.Recipe = recipe;
        Assert.NotNull(ingredient.Recipe);
        Assert.Equal("Pancakes", ingredient.Recipe.Title);
    }
}
