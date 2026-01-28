using CookingApp.Core.Exceptions;

namespace CookingApp.Core.Tests.Exceptions;

public class RecipeNotFoundExceptionTests
{
    [Fact]
    public void RecipeNotFoundException_CanBeCreated_WithRecipeId()
    {
        var recipeId = Guid.NewGuid();
        var exception = new RecipeNotFoundException(recipeId);
        Assert.NotNull(exception);
        Assert.Equal($"Recipe with ID '{recipeId}' was not found.", exception.Message);
    }

    [Fact]
    public void RecipeNotFoundException_InheritsFrom_DomainException()
    {
        var exception = new RecipeNotFoundException();
        Assert.IsType<RecipeNotFoundException>(exception);
        Assert.IsAssignableFrom<DomainException>(exception);
    }
}
