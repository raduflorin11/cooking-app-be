using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Common.Ingredient;
using Application.Recipes.Create;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;
using SharedKernel;

namespace Application.Tests.Recipes.Create;

public class CreateRecipeCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IUserContext> _userContextMock = new();
    private readonly Mock<IDateTimeProvider> _dateTimeProviderMock = new();

    [Fact]
    public async Task Handle_WhenUserMissing_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User>());

        _userContextMock.SetupGet(x => x.UserId).Returns(userId);
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var handler = new CreateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object, _dateTimeProviderMock.Object);

        var command = new CreateRecipeCommand(
            "Title",
            "Description",
            new List<string> { "Step 1" },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(20),
            2,
            new List<IngredientDto> { new IngredientDto { Name = "Sugar", Quantity = 1, Unit = "tbsp" } });

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        _contextMock.Verify(c => c.Users, Times.Once);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        _contextMock.Verify(c => c.Recipes, Times.Never);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenValid_CreatesRecipe()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var users = new List<User> { user };
        var recipes = new List<Recipe>();

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        var recipesSet = MockDbSetBuilder.CreateMockDbSetFromList(recipes);
        recipesSet.Setup(r => r.Add(It.IsAny<Recipe>())).Callback<Recipe>(recipes.Add);

        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);
        _contextMock.Setup(c => c.Recipes).Returns(recipesSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        _userContextMock.SetupGet(x => x.UserId).Returns(user.Id);

        var handler = new CreateRecipeCommandHandler(_contextMock.Object, _userContextMock.Object, _dateTimeProviderMock.Object);

        var command = new CreateRecipeCommand(
            "Title",
            "Description",
            new List<string> { "Step 1", "Step 2" },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(20),
            2,
            new List<IngredientDto> { new IngredientDto { Name = "Sugar", Quantity = 1, Unit = "tbsp" } });

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotEqual(Guid.Empty, result.Value);
        Assert.Single(recipes);
        Assert.Equal(user.Id, recipes[0].CreatedByUserId);
        Assert.Equal("Title", recipes[0].Title);
        Assert.Single(recipes[0].Ingredients);
        Assert.NotEqual(Guid.Empty, recipes[0].Ingredients[0].Id);
        _contextMock.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
