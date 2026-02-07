using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Common.Ingredient;
using Application.Recipes.Create;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;

namespace Application.Tests.Recipes.Create;

public class CreateRecipeCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();

    [Fact]
    public async Task Handle_WhenUserMissing_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var users = new List<User>();
        var recipes = new List<Recipe>();

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        var recipesSet = MockDbSetBuilder.CreateMockDbSetFromList(recipes);

        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);
        _contextMock.Setup(c => c.Recipes).Returns(recipesSet.Object);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(userId);

        var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
        dateTimeProvider.SetupGet(d => d.UtcNow).Returns(DateTime.UtcNow);

        var handler = new CreateRecipeCommandHandler(_contextMock.Object, userContext.Object, dateTimeProvider.Object);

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
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenValid_CreatesRecipe()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var users = new List<User> { user };
        var recipes = new List<Recipe>();
        var now = DateTime.UtcNow;

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        var recipesSet = MockDbSetBuilder.CreateMockDbSetFromList(recipes);
        recipesSet.Setup(r => r.Add(It.IsAny<Recipe>())).Callback<Recipe>(recipes.Add);

        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);
        _contextMock.Setup(c => c.Recipes).Returns(recipesSet.Object);
        _contextMock.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(user.Id);

        var dateTimeProvider = new Mock<SharedKernel.IDateTimeProvider>();
        dateTimeProvider.SetupGet(d => d.UtcNow).Returns(now);

        var handler = new CreateRecipeCommandHandler(_contextMock.Object, userContext.Object, dateTimeProvider.Object);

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
