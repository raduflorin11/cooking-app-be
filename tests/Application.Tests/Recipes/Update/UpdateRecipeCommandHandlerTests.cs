using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Common.Authorization;
using Application.Recipes.Update;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;
using SharedKernel;

namespace Application.Tests.Recipes.Update;

public class UpdateRecipeCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IAuthorizationService> _authorizationServiceMock = new();
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock = new();

    [Fact]
    public async Task Handle_WhenRecipeDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var emptySet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe>());
        _contextMock.Setup(c => c.Recipes).Returns(emptySet.Object);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);
        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_InstructionsEmpty_ReplacesWithEmpty()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateDefault();
        recipe.Id = recipeId;
        recipe.CreatedByUserId = user.Id;
        recipe.Instructions = new List<string> { "A", "B" };

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: new List<string>(),
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(recipe.Instructions);
        Assert.Equal(DateTime.UtcNow, recipe.UpdatedAt, TimeSpan.FromSeconds(1));
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<IEnumerable<Ingredient>>()), Times.Never);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_NoIngredientsProvided_LeavesIngredientsUnchanged()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var originalIds = recipe.Ingredients.Select(i => i.Id).ToList();

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);

        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(originalIds, recipe.Ingredients.Select(i => i.Id).ToList());
        Assert.Equal(DateTime.UtcNow, recipe.UpdatedAt, TimeSpan.FromSeconds(1));
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<IEnumerable<Ingredient>>()), Times.Never);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Validator_FlagsNegativeIngredientQuantity()
    {
        // Arrange
        var command = new UpdateRecipeCommand(
            RecipeId: Guid.NewGuid(),
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(null, "Flour", -5m, "g")
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        var validator = new UpdateRecipeValidation();

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Ingredient quantity must be greater than zero"));
    }

    [Fact]
    public async Task Handle_UpdateIngredientQuantity_UpdatesExistingIngredient()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var originalIngredientCount = recipe.Ingredients.Count();
        var originalIngredient = recipe.Ingredients.First();

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var newQuantity = 450m;
        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(originalIngredient.Id, null, newQuantity, null)
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(originalIngredient.Quantity, recipe.Ingredients.First(i => i.Id == originalIngredient.Id).Quantity);
        Assert.Equal(originalIngredient.Name, recipe.Ingredients.First(i => i.Id == originalIngredient.Id).Name);
        Assert.Equal(newQuantity, recipe.Ingredients.First(i => i.Id == originalIngredient.Id).Quantity);
        Assert.Equal(DateTime.UtcNow, recipe.UpdatedAt, TimeSpan.FromSeconds(1));
        Assert.Equal(originalIngredient.Id, recipe.Ingredients.First(i => i.Id == originalIngredient.Id).Id);
        Assert.NotEqual(originalIngredientCount, result.Value.Ingredients.Count());
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<IEnumerable<Ingredient>>()), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AddNewIngredient_AddsIngredient()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var originalCount = recipe.Ingredients.Count;

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var incoming = recipe.Ingredients
            .Select(i => new UpdateIngredientDto(i.Id, null, null, null))
            .ToList();
        incoming.Add(new UpdateIngredientDto(null, "New Ingredient", 5m, "pcs"));

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: incoming,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(originalCount + 1, recipe.Ingredients.Count);
        Assert.Equal(DateTime.UtcNow, recipe.UpdatedAt, TimeSpan.FromSeconds(1));
        var added = recipe.Ingredients.FirstOrDefault(i => i.Name == "New Ingredient" && i.Quantity == 5m);
        Assert.NotNull(added);
        Assert.NotEqual(Guid.Empty, added!.Id);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UpdateIngredientNameAndUnit_UpdatesFields()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var ing = recipe.Ingredients.First();
        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(ing.Id, "Renamed", null, "tbsp")
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var updated = recipe.Ingredients.First(i => i.Id == ing.Id);
        Assert.Equal("Renamed", updated.Name);
        Assert.Equal("tbsp", updated.Unit);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        Assert.Contains(result.Value.Ingredients, d => d.Name == "Renamed" && d.Unit == "tbsp");
    }

    [Fact]
    public async Task Handle_ReplaceInstructions_ReplacesList()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateDefault();
        recipe.Id = recipeId;
        recipe.CreatedByUserId = user.Id;
        recipe.Instructions = new List<string> { "Old 1", "Old 2" };

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: new List<string> { "New 1", "New 2", "New 3" },
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, recipe.Instructions.Count);
        Assert.Equal("New 1", recipe.Instructions[0]);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UpdateScalars_UpdatesTitleAndServings()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateDefault();
        recipe.CreatedByUserId = user.Id;
        recipe.Id = recipeId;

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: "Brand New Title",
            Description: null,
            Instructions: null,
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: 10
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Brand New Title", recipe.Title);
        Assert.Equal(10, recipe.Servings);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<List<Ingredient>>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ProvideEmptyIngredients_RemovesAllIngredients()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>(),
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(recipe.Ingredients);
        Assert.Empty(result.Value.Ingredients);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<List<Ingredient>>()), Times.Once);
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
    }

    [Fact]
    public void Validator_FlagsMissingNameForNewIngredient()
    {
        // Arrange
        var command = new UpdateRecipeCommand(
            RecipeId: Guid.NewGuid(),
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(null, null, 5m, "g")
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        var validator = new UpdateRecipeValidation();

        // Act
        var result = validator.Validate(command);

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("Ingredient name is required"));
    }

    [Fact]
    public async Task Handle_RemoveIngredientByOmission_RemovesIngredient()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var keepId = recipe.Ingredients.First().Id;
        var removeId = recipe.Ingredients.Skip(1).First().Id;

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(keepId, null, null, null)
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(recipe.Ingredients, i => i.Id == removeId);
        Assert.DoesNotContain(result.Value.Ingredients, i => i.Id == removeId);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.Is<List<Ingredient>>(ings => ings.Any(i => i.Id == removeId))), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _dateTimeProviderMock.VerifyGet(d => d.UtcNow, Times.Once);
        _authorizationServiceMock.Verify(a => a.EnsureOwner(recipeId), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUnknownIngredientId_ReturnsValidationFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var unknownId = Guid.NewGuid();

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(unknownId, null, 123m, null)
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.InvalidIngredient", result.Error.Code);
        _dateTimeProviderMock.VerifyGet(d => d.UtcNow, Times.Never);
        _authorizationServiceMock.Verify(a => a.EnsureOwner(recipeId), Times.Once);
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<List<Ingredient>>()), Times.Never);
        _contextMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _contextMock.Verify(r => r.Recipes.Update(It.IsAny<Recipe>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenRequesterIsNotOwner_ReturnsUnauthorised()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var owner = UserBuilder.CreateWithId(Guid.NewGuid());
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, owner.Id, owner);

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);

        // user is NOT the owner
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Failure(AuthorizationErrors.Unauthorized()));

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: "New Title",
            Description: null,
            Instructions: null,
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Authorization.Unauthorized", result.Error.Code);
        _authorizationServiceMock.Verify(a => a.EnsureOwner(recipeId), Times.Once);
        _contextMock.Verify(i => i.Ingredients.Add(It.IsAny<Ingredient>()), Times.Never);
        _contextMock.Verify(i => i.Ingredients.RemoveRange(It.IsAny<List<Ingredient>>()), Times.Never);
        _contextMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _dateTimeProviderMock.VerifyGet(d => d.UtcNow, Times.Never);
    }

    [Fact]
    public async Task Handle_AppendInstruction_AddsInstruction()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateDefault();
        recipe.Id = recipeId;
        recipe.Instructions = new List<string> { "Step A" };
        recipe.CreatedByUserId = user.Id;

        var recipeDbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(recipeDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _dateTimeProviderMock.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);
        _authorizationServiceMock.Setup(a => a.EnsureOwner(recipeId)).Returns(Result.Success());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _authorizationServiceMock.Object, _dateTimeProviderMock.Object);

        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: new List<string> { "Step A", "Step B" },
            Ingredients: null,
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Contains("Step B", result.Value.Instructions);
        Assert.Equal(recipe.Instructions, result.Value.Instructions);
        _authorizationServiceMock.Verify(a => a.EnsureOwner(recipeId), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
