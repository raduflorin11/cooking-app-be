namespace Application.Common.Ingredient;

public sealed record IngredientDto
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Quantity { get; init; }
    public string Unit { get; init; }

}
