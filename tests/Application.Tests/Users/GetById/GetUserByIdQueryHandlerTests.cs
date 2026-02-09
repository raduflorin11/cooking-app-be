using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Common.Authorization;
using Application.Tests.Common.Builders;
using Application.Users.GetById;
using Domain.Entities;
using Moq;
using SharedKernel;

namespace Application.Tests.Users.GetById;

public class GetUserByIdQueryHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();
    private readonly Mock<IAuthorizationService> _authorizationServiceMock = new();

    [Fact]
    public async Task Handle_WhenUserIdDoesNotMatch_ReturnsUnauthorized()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var users = new List<User> { user };

        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(users);
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        _authorizationServiceMock
            .Setup(a => a.EnsureOwner(user.Id))
            .Returns(Result.Failure(AuthorizationErrors.Unauthorized()));

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, _authorizationServiceMock.Object);

        // Act
        var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Authorization.Unauthorized", result.Error.Code);
        _authorizationServiceMock.Verify(a => a.EnsureOwner(user.Id), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenUserNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User>());
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        _authorizationServiceMock
            .Setup(a => a.EnsureOwner(userId))
            .Returns(Result.Success());

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, _authorizationServiceMock.Object);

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

        _authorizationServiceMock
            .Setup(a => a.EnsureOwner(user.Id))
            .Returns(Result.Success());

        var handler = new GetUserByIdQueryHandler(_contextMock.Object, _authorizationServiceMock.Object);

        // Act
        var result = await handler.Handle(new GetUserByIdQuery(user.Id), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(user.Id, result.Value.Id);
        Assert.Equal(user.Email, result.Value.Email);
    }
}
