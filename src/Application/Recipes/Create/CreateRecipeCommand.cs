using Application.Abstractions.Messaging;

namespace Application.Recipes.Create;

public sealed record CreateRecipeCommand(
    string Title,
    string Description,
    List<string> Instructions,
    TimeSpan PreparationTime,
    TimeSpan CookingTime,
    int Servings,
    List<IngredientDto> Ingredients)
    : ICommand<Guid>;