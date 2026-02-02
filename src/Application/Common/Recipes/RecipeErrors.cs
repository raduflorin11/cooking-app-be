using SharedKernel;

namespace Application.Common.Recipes;

public static class RecipeErrors
{
    public static Error NotFound(Guid recipeId) =>
        Error.NotFound(
            code: "Recipe.NotFound",
            description: $"Recipe with ID '{recipeId}' was not found.");

    public static Error Unauthorised() =>
        Error.Unauthorized(
            code: "Recipe.Unauthorised",
            description: "You are not authorized to access this recipe.");
}
