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

    public static Error InvalidIngredient(Guid ingredientId) =>
        Error.Failure(
            code: "Recipe.InvalidIngredient",
            description: $"Ingredient with ID '{ingredientId}' does not belong to recipe.");

    public static Error Concurrency() =>
        Error.Conflict(
            code: "Recipe.Concurrency",
            description: "Recipe or ingredients were modified by another request.");
}
