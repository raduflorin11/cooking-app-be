using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Common.Authorization;
using Application.Recipes.GetById;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;
using SharedKernel;

namespace Application.Tests.Recipes.GetById;

public class GetRecipeByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IAuthorizationService> _userAuthorizationMock = new();
    [Fact]
    public async Task Handle_WhenRecipeExists_ReturnsRecipe()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var testUser = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, testUser.Id, testUser);

        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe> { recipe }.AsQueryable());

        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        _userAuthorizationMock
            .Setup(a => a.EnsureOwner(recipe.CreatedByUserId))
            .Returns(Result.Success());

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, _userAuthorizationMock.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
        _contextMock.Verify(c => c.Recipes, Times.Once);
        _userAuthorizationMock.Verify(a => a.EnsureOwner(recipe.CreatedByUserId), Times.Once);
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(recipeId, result.Value.Id);
        Assert.Equal("Chocolate Cake", result.Value.Title);
        Assert.Equal("Delicious homemade chocolate cake", result.Value.Description);
        Assert.Equal(4, result.Value.Ingredients.Count);
    }

    [Fact]
    public async Task Handle_WhenRecipeDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe>().AsQueryable());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, _userAuthorizationMock.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
        _contextMock.Verify(c => c.Recipes, Times.Once);
        _userAuthorizationMock.Verify(a => a.EnsureOwner(It.IsAny<Guid>()), Times.Never);
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenRequesterIsNotOwner_ReturnsUnauthorised()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        var owner = UserBuilder.CreateWithId(ownerId);
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, ownerId, owner);

        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe> { recipe }.AsQueryable());

        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        _userAuthorizationMock
            .Setup(a => a.EnsureOwner(recipe.CreatedByUserId))
            .Returns(Result.Failure(AuthorizationErrors.Unauthorized()));

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, _userAuthorizationMock.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
        _contextMock.Verify(c => c.Recipes, Times.Once);
        _userAuthorizationMock.Verify(a => a.EnsureOwner(recipe.CreatedByUserId), Times.Once);
        Assert.True(result.IsFailure);
        Assert.Equal("Authorization.Unauthorized", result.Error.Code);
    }
}