using Domain.Entities;

namespace Application.Tests.Common.Builders;

public class IngredientBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Default Ingredient";
    private decimal _quantity = 100;
    private string _unit = "grams";
    private Guid? _recipeId;


    public IngredientBuilder WithId(Guid id) { _id = id; return this; }

    public IngredientBuilder WithName(string name) { _name = name; return this; }

    public IngredientBuilder WithQuantity(decimal quantity) { _quantity = quantity; return this; }

    public IngredientBuilder WithUnit(string unit) { _unit = unit; return this; }

    public IngredientBuilder WithRecipeId(Guid? recipeId) { _recipeId = recipeId; return this; }

    public Ingredient Build()
    {
        return new Ingredient
        {
            Id = _id,
            Name = _name,
            Quantity = _quantity,
            Unit = _unit,
            RecipeId = _recipeId
        };
    }

    public static List<Ingredient> CreateChocolateCakeIngredients(Guid recipeId)
    {
        return new List<Ingredient>
        {
            new IngredientBuilder()
                .WithName("Flour")
                .WithQuantity(200)
                .WithUnit("grams")
                .WithRecipeId(recipeId)
                .Build(),
            new IngredientBuilder()
                .WithName("Sugar")
                .WithQuantity(150)
                .WithUnit("grams")
                .WithRecipeId(recipeId)
                .Build(),
            new IngredientBuilder()
                .WithName("Cocoa Powder")
                .WithQuantity(50)
                .WithUnit("grams")
                .WithRecipeId(recipeId)
                .Build(),
            new IngredientBuilder()
                .WithName("Eggs")
                .WithQuantity(3)
                .WithUnit("pieces")
                .WithRecipeId(recipeId)
                .Build()
        };
    }

    public static Ingredient CreateDefault() => new IngredientBuilder().Build();
}
