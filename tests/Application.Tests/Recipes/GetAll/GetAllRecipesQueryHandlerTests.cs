using Application.Abstractions.Data;
using Application.Recipes.GetAll;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;

namespace Application.Tests.Recipes.GetAll;

public class GetAllRecipesQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    [Fact]
    public async Task Handle_RecipesExist_ReturnsAllRecipes()
    {
        // Arrange
        var recipeIdOne = Guid.NewGuid();
        var testRecipeOne = RecipeBuilder.CreateChocolateCakeRecipe(recipeIdOne);
        var testRecipeTwo = RecipeBuilder.CreateDefault();

        var dbContext = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe>
        {
            testRecipeOne,
            testRecipeTwo
        });

        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);

        var handler = new GetAllRecipesQueryHandler(_contextMock.Object);

        // Act
        var result = await handler.Handle(new GetAllRecipesQuery(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count);
        Assert.Contains(result.Value, r => r.Id == recipeIdOne);
        Assert.Contains(result.Value, r => r.Id == testRecipeTwo.Id);
        Assert.Contains(result.Value, r => r.Title == "Chocolate Cake");
    }

    [Fact]
    public async Task Handle_NoRecipesExist_ReturnsEmptyList()
    {
        // Arrange
        var dbContext = MockDbSetBuilder.CreateMockDbSetFromList(new List<Recipe>());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);
        var handler = new GetAllRecipesQueryHandler(_contextMock.Object);

        // Act
        var result = await handler.Handle(new GetAllRecipesQuery(), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }
}
