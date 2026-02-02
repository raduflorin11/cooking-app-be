using Application.Common.Ingredient;

namespace Application.Common.Recipes;

public sealed record RecipeResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; }
    public string Description { get; init; }
    public List<string> Instructions { get; init; }
    public List<IngredientDto> Ingredients { get; init; }
    public TimeSpan PreparationTime { get; init; }
    public TimeSpan CookingTime { get; init; }
    public int Servings { get; init; }
}