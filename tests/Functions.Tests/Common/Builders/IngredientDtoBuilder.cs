using System;
using Application.Common.Ingredient;

namespace Functions.Tests.Common.Builders;

public class IngredientDtoBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Ingredient";
    private decimal _quantity = 100;
    private string _unit = "grams";

    public IngredientDtoBuilder WithId(Guid id) { _id = id; return this; }
    public IngredientDtoBuilder WithName(string name) { _name = name; return this; }
    public IngredientDtoBuilder WithQuantity(decimal quantity) { _quantity = quantity; return this; }
    public IngredientDtoBuilder WithUnit(string unit) { _unit = unit; return this; }

    public IngredientDto Build() => new IngredientDto { Id = _id, Name = _name, Quantity = _quantity, Unit = _unit };

    public static IngredientDto CreateDefault() => new IngredientDtoBuilder().Build();
}
