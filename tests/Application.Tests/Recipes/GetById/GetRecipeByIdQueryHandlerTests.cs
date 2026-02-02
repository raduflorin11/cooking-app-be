using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Recipes.GetById;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;

namespace Application.Tests.Recipes.GetById;

public class GetRecipeByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    [Fact]
    public async Task Handle_WhenRecipeExists_ReturnsRecipe()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var testUser = UserBuilder.CreateDefault();
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, testUser.Id, testUser);

        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe> { recipe }.AsQueryable());

        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);

        var mockUserContext = new Mock<IUserContext>();
        mockUserContext.Setup(uc => uc.UserId).Returns(testUser.Id);

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, mockUserContext.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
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

        var mockUserContext = new Mock<IUserContext>();

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, mockUserContext.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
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

        var userContextMock = new Mock<IUserContext>();
        userContextMock.Setup(uc => uc.UserId).Returns(otherUserId);

        var handler = new GetRecipeByIdQueryHandler(_contextMock.Object, userContextMock.Object);

        // Act
        var result = await handler.Handle( new GetRecipeByIdQuery(recipeId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.Unauthorised", result.Error.Code);
    }
}