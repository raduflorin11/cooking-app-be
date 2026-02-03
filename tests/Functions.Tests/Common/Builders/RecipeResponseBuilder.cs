using System;
using System.Collections.Generic;
using System.Linq;
using Application.Common.Ingredient;
using Application.Common.Recipes;

namespace Functions.Tests.Common.Builders;

public class RecipeResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _title = "Test Recipe";
    private string _description = "Test recipe description";
    private List<string> _instructions = new() { "Step 1", "Step 2" };
    private List<IngredientDto> _ingredients = new();
    private TimeSpan _preparationTime = TimeSpan.FromMinutes(10);
    private TimeSpan _cookingTime = TimeSpan.FromMinutes(20);
    private int _servings = 2;

    public RecipeResponseBuilder WithId(Guid id) { _id = id; return this; }
    public RecipeResponseBuilder WithTitle(string title) { _title = title; return this; }
    public RecipeResponseBuilder WithDescription(string description) { _description = description; return this; }
    public RecipeResponseBuilder WithInstructions(List<string> instructions) { _instructions = instructions; return this; }
    public RecipeResponseBuilder WithIngredients(List<IngredientDto> ingredients) { _ingredients = ingredients; return this; }
    public RecipeResponseBuilder WithPreparationTime(TimeSpan ts) { _preparationTime = ts; return this; }
    public RecipeResponseBuilder WithCookingTime(TimeSpan ts) { _cookingTime = ts; return this; }
    public RecipeResponseBuilder WithServings(int servings) { _servings = servings; return this; }

    public RecipeResponse Build()
    {
        return new RecipeResponse
        {
            Id = _id,
            Title = _title,
            Description = _description,
            Instructions = _instructions,
            Ingredients = _ingredients,
            PreparationTime = _preparationTime,
            CookingTime = _cookingTime,
            Servings = _servings
        };
    }

    public static RecipeResponse CreateDefault() => new RecipeResponseBuilder().Build();

    public static List<RecipeResponse> CreateList(params RecipeResponse[] items) => items.ToList();

    public static RecipeResponse CreateWithId(Guid id) => new RecipeResponseBuilder().WithId(id).Build();
}
