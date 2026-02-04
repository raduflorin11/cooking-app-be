using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using SharedKernel;

namespace Application.Recipes.Update;

public sealed record UpdateRecipeCommand(
    Guid RecipeId,
    string? Title,
    string? Description,
    List<string>? Instructions,
    List<UpdateIngredientDto>? Ingredients,
    TimeSpan? PreparationTime,
    TimeSpan? CookingTime,
    int? Servings)
    : ICommand<RecipeResponse>;

public sealed record UpdateIngredientDto(Guid? Id, string? Name, decimal? Quantity, string? Unit);
