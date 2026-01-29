namespace Application.Recipes.Create;

public record IngredientDto(
    string Name,
    decimal Quantity,
    string Unit);
