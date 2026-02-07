using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Recipes.Update;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;
using Xunit;
using SharedKernel;

namespace Application.Tests.Recipes.Update;

public class UpdateRecipeCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IUserContext> _userContextMock = new();

    [Fact]
    public async Task Handle_WhenRecipeDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var emptySet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe>());
        _contextMock.Setup(c => c.Recipes).Returns(emptySet.Object);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);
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

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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

        var ingredientId = recipe.Ingredients.First().Id;

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

        var newQuantity = 450m;
        var command = new UpdateRecipeCommand(
            RecipeId: recipeId,
            Title: null,
            Description: null,
            Instructions: null,
            Ingredients: new List<UpdateIngredientDto>
            {
                new UpdateIngredientDto(ingredientId, null, newQuantity, null)
            },
            PreparationTime: null,
            CookingTime: null,
            Servings: null
        );

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        var updated = recipe.Ingredients.First(i => i.Id == ingredientId);
        Assert.Equal(newQuantity, updated.Quantity);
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

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        // also ensure response contains updated values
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

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
    }

    [Fact]
    public async Task Handle_ProvideEmptyIngredients_RemovesAllIngredients()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        var ingredientsDbSet = MockDbSetBuilder.CreateMockDbSetFromList(recipe.Ingredients);
        _contextMock.Setup(c => c.Ingredients).Returns(ingredientsDbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUnknownIngredientId_ReturnsValidationFailure()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var user = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, user.Id, user);

        var unknownId = Guid.NewGuid();

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        _userContextMock.Setup(uc => uc.UserId).Returns(Guid.NewGuid());

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        Assert.Equal("Recipe.Unauthorised", result.Error.Code);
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

        var dbSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe> { recipe });
        _contextMock.Setup(c => c.Recipes).Returns(dbSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.Setup(uc => uc.UserId).Returns(user.Id);

        var handler = new UpdateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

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
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
