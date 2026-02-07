using Functions.Endpoints.Recipes;

namespace Functions.Tests.Common.Builders;

public sealed class CreateRecipeRequestBuilder
{
    private string _title = "Test Recipe";
    private string _description = "Test Description";
    private List<string> _instructions = new() { "Step 1", "Step 2" };
    private TimeSpan _preparationTime = TimeSpan.FromMinutes(15);
    private TimeSpan _cookingTime = TimeSpan.FromMinutes(30);
    private int _servings = 4;
    private List<Create.CreateIngredientRequest> _ingredients = new()
    {
        new Create.CreateIngredientRequest("Flour", 500, "grams")
    };

    public CreateRecipeRequestBuilder WithTitle(string title) { _title = title; return this; }
    public CreateRecipeRequestBuilder WithDescription(string description) { _description = description; return this; }
    public CreateRecipeRequestBuilder WithInstructions(List<string> instructions) { _instructions = instructions; return this; }
    public CreateRecipeRequestBuilder WithPreparationTime(TimeSpan preparationTime) { _preparationTime = preparationTime; return this; }
    public CreateRecipeRequestBuilder WithCookingTime(TimeSpan cookingTime) { _cookingTime = cookingTime; return this; }
    public CreateRecipeRequestBuilder WithServings(int servings) { _servings = servings; return this; }
    public CreateRecipeRequestBuilder WithIngredients(List<Create.CreateIngredientRequest> ingredients) { _ingredients = ingredients; return this; }

    public Create.CreateRecipeRequest Build()
    {
        return new Create.CreateRecipeRequest(
            _title,
            _description,
            _instructions,
            _preparationTime,
            _cookingTime,
            _servings,
            _ingredients);
    }

    public static Create.CreateRecipeRequest CreateDefault() => new CreateRecipeRequestBuilder().Build();
}
