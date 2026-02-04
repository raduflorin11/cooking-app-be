using Application.Abstractions.Authentication;
using Application.Abstractions.Data;
using Application.Tests.Common.Builders;
using Application.Users.Login;
using Domain.Entities;
using Moq;

namespace Application.Tests.Users.Login;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IApplicationDbContext> _contextMock = new();

    [Fact]
    public async Task Handle_WhenUserDoesNotExist_ReturnsNotFoundByEmail()
    {
        // Arrange
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User>());
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var passwordHasher = new Mock<IPasswordHasher>();
        var tokenProvider = new Mock<ITokenProvider>();

        var handler = new LoginUserCommandHandler(_contextMock.Object, passwordHasher.Object, tokenProvider.Object);

        // Act
        var result = await handler.Handle(new LoginUserCommand("no@one.com", "p"), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFoundByEmail", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenPasswordIncorrect_ReturnsNotFoundByEmail()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User> { user });
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        var tokenProvider = new Mock<ITokenProvider>();

        var handler = new LoginUserCommandHandler(_contextMock.Object, passwordHasher.Object, tokenProvider.Object);

        // Act
        var result = await handler.Handle(new LoginUserCommand(user.Email, "bad"), CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFoundByEmail", result.Error.Code);
    }

    [Fact]
    public async Task Handle_WhenPasswordCorrect_ReturnsToken()
    {
        // Arrange
        var user = UserBuilder.CreateDefault();
        var usersSet = MockDbSetBuilder.CreateMockDbSetFromList(new List<User> { user });
        _contextMock.Setup(c => c.Users).Returns(usersSet.Object);

        var passwordHasher = new Mock<IPasswordHasher>();
        passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        var tokenProvider = new Mock<ITokenProvider>();
        tokenProvider.Setup(t => t.CreateToken(It.IsAny<User>())).Returns("token123");

        var handler = new LoginUserCommandHandler(_contextMock.Object, passwordHasher.Object, tokenProvider.Object);

        // Act
        var result = await handler.Handle(new LoginUserCommand(user.Email, "good"), CancellationToken.None);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("token123", result.Value);
    }
}
