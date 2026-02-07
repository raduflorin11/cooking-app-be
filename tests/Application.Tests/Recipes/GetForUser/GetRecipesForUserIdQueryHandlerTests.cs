using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Recipes.GetForUser;
using Application.Tests.Common.Builders;
using Domain.Entities;
using Moq;

namespace Application.Tests.Recipes.GetForUser;

public class GetRecipesForUserIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IUserContext> _userContextMock = new();

    [Fact]
    public async Task Handle_WhenUserHasRecipes_ReturnsRecipes()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var testUser = UserBuilder.CreateWithId(userId);
        var recipes = new List<Recipe>
        {
            RecipeBuilder.CreateChocolateCakeRecipe(Guid.NewGuid(), userId, testUser),
            RecipeBuilder.CreateChocolateCakeRecipe(Guid.NewGuid(), userId, testUser)
        };
        var dbContext = MockDbSetBuilder.CreateMockDbSet(recipes.AsQueryable());
        _contextMock.Setup(c => c.Recipes).Returns(dbContext.Object);

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User> { testUser });
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        _userContextMock.Setup(uc => uc.UserId).Returns(userId);
        var handler = new GetRecipesForUserIdQueryHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new GetRecipesForUserIdQuery(userId), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Equal(2, result.Value.Count);
    }

    [Fact]
    public async Task Handle_WhenUserHasNoRecipes_ReturnsEmptyList()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var userSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User> { UserBuilder.CreateWithId(userId) });
        var emptyRecipesSet = MockDbSetBuilder.CreateEmptyMockDbSet<Recipe>();

        _contextMock.Setup(c => c.Users).Returns(userSet.Object);
        _userContextMock.Setup(uc => uc.UserId).Returns(userId);
        _contextMock.Setup(c => c.Recipes).Returns(emptyRecipesSet.Object);

        var handler = new GetRecipesForUserIdQueryHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new GetRecipesForUserIdQuery(userId), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value);
        Assert.Empty(result.Value);
    }

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var usetSet = MockDbSetBuilder.CreateEmptyMockDbSet<User>();

        _contextMock.Setup(c => c.Users).Returns(usetSet.Object);
        _userContextMock.Setup(uc => uc.UserId).Returns(userId);

        var handler = new GetRecipesForUserIdQueryHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new GetRecipesForUserIdQuery(userId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenUserIdDoesNotMatchQuery_ReturnsUnauthorised()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var users = new List<User> { user };

        var usersSet = MockDbSetBuilder.CreateMockDbSet<User>(users.AsQueryable());
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);
        _userContextMock.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var handler = new GetRecipesForUserIdQueryHandler(_contextMock.Object, _userContextMock.Object);

        // Act
        var result = await handler.Handle(new GetRecipesForUserIdQuery(user.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Users.Unauthorized", result.Error.Code);
    }
}
