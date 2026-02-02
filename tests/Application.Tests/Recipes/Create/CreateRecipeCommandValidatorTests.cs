using Application.Common.Ingredient;
using Application.Recipes.Create;

namespace Application.Tests.Recipes.Create;

public class CreateRecipeCommandValidatorTests
{
    [Fact]
    public void Validate_WithValidCommand_Passes()
    {
        var validator = new CreateRecipeCommandValidator();

        var command = new CreateRecipeCommand(
            "Title",
            "Description",
            new List<string> { "Step 1" },
            TimeSpan.FromMinutes(5),
            TimeSpan.FromMinutes(10),
            2,
            new List<IngredientDto> { new IngredientDto { Name = "Sugar", Quantity = 1, Unit = "tbsp" } });

        var result = validator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithMissingFields_Fails()
    {
        var validator = new CreateRecipeCommandValidator();

        var command = new CreateRecipeCommand(
            string.Empty,
            string.Empty,
            new List<string>(),
            TimeSpan.Zero,
            TimeSpan.FromMinutes(-1),
            0,
            new List<IngredientDto>());

        var result = validator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title");
        Assert.Contains(result.Errors, e => e.PropertyName == "Ingredients");
    }
}
