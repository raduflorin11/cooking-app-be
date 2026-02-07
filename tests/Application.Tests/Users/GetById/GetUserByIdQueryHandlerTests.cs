using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Tests.Common.Builders;
using Application.Users.GetById;
using Domain.Entities;
using Moq;

namespace Application.Tests.Users.GetById;

public class GetUserByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();

    [Fact]
    public async Task Handle_WhenUserIdDoesNotMatch_ReturnsUnauthorized()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var users = new List<User> { user };

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(Guid.NewGuid());

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, userContext.Object);

        // Act
        var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Users.Unauthorized", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User>());
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(userId);

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, userContext.Object);

        // Act
        var result = await handler.Handle(new GetUserByIdQuery(userId), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenUserExists_ReturnsUser()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User> { user });
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var userContext = new Mock<IUserContext>();
        userContext.SetupGet(x => x.UserId).Returns(user.Id);

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, userContext.Object);

        // Act
        var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value.Id);
        Assert.Equal(user.Email, result.Value.Email);
    }
}
