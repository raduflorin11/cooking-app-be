using Functions.Endpoints.Recipes;

namespace Functions.Tests.Common.Builders;

public sealed class UpdateRecipeRequestBuilder
{
    private Guid _id = Guid.NewGuid();
    private string? _title = "Updated Recipe";
    private string? _description = "Updated Description";
    private List<string>? _instructions = new() { "Step 1" };
    private List<Update.IngredientRequest>? _ingredients = new()
    {
        new Update.IngredientRequest(null, "Flour", 200, "grams")
    };
    private TimeSpan? _preparationTime = TimeSpan.FromMinutes(10);
    private TimeSpan? _cookingTime = TimeSpan.FromMinutes(20);
    private int? _servings = 2;

    public UpdateRecipeRequestBuilder WithId(Guid id) { _id = id; return this; }
    public UpdateRecipeRequestBuilder WithTitle(string? title) { _title = title; return this; }
    public UpdateRecipeRequestBuilder WithDescription(string? description) { _description = description; return this; }
    public UpdateRecipeRequestBuilder WithInstructions(List<string>? instructions) { _instructions = instructions; return this; }
    public UpdateRecipeRequestBuilder WithIngredients(List<Update.IngredientRequest>? ingredients) { _ingredients = ingredients; return this; }
    public UpdateRecipeRequestBuilder WithPreparationTime(TimeSpan? preparationTime) { _preparationTime = preparationTime; return this; }
    public UpdateRecipeRequestBuilder WithCookingTime(TimeSpan? cookingTime) { _cookingTime = cookingTime; return this; }
    public UpdateRecipeRequestBuilder WithServings(int? servings) { _servings = servings; return this; }

    public Update.UpdateRecipeRequest Build()
    {
        return new Update.UpdateRecipeRequest(
            _id,
            _title,
            _description,
            _instructions,
            _ingredients,
            _preparationTime,
            _cookingTime,
            _servings);
    }

    public static Update.UpdateRecipeRequest CreateDefault() => new UpdateRecipeRequestBuilder().Build();
}
