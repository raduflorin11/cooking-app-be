using Domain.Entities;

namespace Application.Tests.Common.Builders;

public class RecipeBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _title = "Default Recipe Title";
    private string _description = "Default Recipe Description";
    private List<string> _instructions = new() { "Step 1", "Step 2" };
    private TimeSpan _preparationTime = TimeSpan.FromMinutes(20);
    private TimeSpan _cookingTime = TimeSpan.FromMinutes(30);
    private int _servings = 4;
    private Guid _createdByUserId = Guid.NewGuid();
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _updatedAt = DateTime.UtcNow;
    private User? _createdByUser;
    private List<Ingredient> _ingredients = new();

    public RecipeBuilder WithId(Guid id) { _id = id; return this; }
    public RecipeBuilder WithTitle(string title) { _title = title; return this; }
    public RecipeBuilder WithDescription(string description) { _description = description; return this; }
    public RecipeBuilder WithInstructions(List<string> instructions) { _instructions = instructions; return this; }
    public RecipeBuilder WithPreparationTime(TimeSpan preparationTime) { _preparationTime = preparationTime; return this; }
    public RecipeBuilder WithCookingTime(TimeSpan cookingTime) { _cookingTime = cookingTime; return this; }
    public RecipeBuilder WithServings(int servings) { _servings = servings; return this; }
    public RecipeBuilder WithCreatedByUserId(Guid userId) { _createdByUserId = userId; return this; }
    public RecipeBuilder WithCreatedByUser(User user) { _createdByUser = user; return this; }
    public RecipeBuilder WithCreatedAt(DateTime createdAt) { _createdAt = createdAt; return this; }
    public RecipeBuilder WithUpdatedAt(DateTime updatedAt) { _updatedAt = updatedAt; return this; }
    public RecipeBuilder WithIngredients(List<Ingredient> ingredients) { _ingredients = ingredients; return this; }

    public Recipe Build()
    {
        return new Recipe
        {
            Id = _id,
            Title = _title,
            Description = _description,
            Instructions = _instructions,
            PreparationTime = _preparationTime,
            CookingTime = _cookingTime,
            Servings = _servings,
            CreatedByUserId = _createdByUserId,
            CreatedByUser = _createdByUser,
            CreatedAt = _createdAt,
            UpdatedAt = _updatedAt,
            Ingredients = _ingredients
        };
    }

    /// <summary>
    /// Create a chocolate cake recipe with all default values
    /// </summary>
    public static Recipe CreateChocolateCakeRecipe(Guid? recipeId = null, Guid? userId = null, User? user = null)
    {
        var actualRecipeId = recipeId ?? Guid.NewGuid();
        var actualUserId = userId ?? Guid.NewGuid();

        var ingredients = IngredientBuilder.CreateChocolateCakeIngredients(actualRecipeId);

        return new RecipeBuilder()
            .WithId(actualRecipeId)
            .WithTitle("Chocolate Cake")
            .WithDescription("Delicious homemade chocolate cake")
            .WithInstructions(new List<string>
            {
                "Preheat oven to 350°F",
                "Mix dry ingredients",
                "Add wet ingredients",
                "Bake for 30 minutes"
            })
            .WithPreparationTime(TimeSpan.FromMinutes(20))
            .WithCookingTime(TimeSpan.FromMinutes(30))
            .WithServings(8)
            .WithCreatedByUserId(actualUserId)
            .WithCreatedByUser(user ?? UserBuilder.CreateWithId(actualUserId))
            .WithIngredients(ingredients)
            .Build();
    }

    public static Recipe CreateDefault() => new RecipeBuilder().Build();
}
