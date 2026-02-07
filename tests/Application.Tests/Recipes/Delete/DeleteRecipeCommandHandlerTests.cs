using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Recipes.Delete;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;

namespace Application.Tests.Recipes.Delete;

public class DeleteRecipeCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IUserContext> _userContextMock = new();

    [Fact]
    public async Task Handle_WhenRecipeExists_ReturnsSuccess_And_SavesChanges()
    {
        // Arrange
        var testUser = UserBuilder.CreateDefault();
        var recipeForDelete = RecipeBuilder.CreateChocolateCakeRecipe(Guid.NewGuid(), testUser.Id, testUser);

        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe> { recipeForDelete }.AsQueryable());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        _userContextMock.Setup(uc => uc.UserId).Returns(testUser.Id);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var handler = new DeleteRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new DeleteRecipeCommand(recipeForDelete.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        _contextMock.Verify(c => c.Recipes.Remove(It.Is<Recipe>(r => r.Id == recipeForDelete.Id)), Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRecipeDoesNotExist_DoesNotCallSaveChanges()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe>().AsQueryable());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);

        var handler = new DeleteRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new DeleteRecipeCommand(recipeId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.NotFound", result.Error.Code);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _contextMock.Verify(c => c.Recipes.Remove(It.IsAny<Recipe>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenUserNotOwner_ReturnsUnauthorised()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        var owner = UserBuilder.CreateWithId(ownerId);
        var recipe = RecipeBuilder.CreateChocolateCakeRecipe(recipeId, ownerId, owner);

        var dbContext = MockDbSetBuilder.CreateMockDbSet(new List<Recipe> { recipe }.AsQueryable());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        _userContextMock.Setup(uc => uc.UserId).Returns(otherUserId);

        var handler = new DeleteRecipeCommandHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new DeleteRecipeCommand(recipeId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Recipe.Unauthorised", result.Error.Code);
    }
}
