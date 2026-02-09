using Application.Abstractions.Authentication;
using Infrastructure.Authorization;
using Moq;
using Xunit;

namespace Infrastructure.Tests.Authorization;

public class AuthorizationServiceTests
{
    private readonly Mock<IUserContext> _currentUserMock = new();

    [Fact]
    public void EnsureOwner_WhenUserIsOwner_ReturnsSuccess()
    {
        // Arrange
        var userId = Guid.NewGuid();
        _currentUserMock.Setup(u => u.UserId).Returns(userId);

        var authorizationService = new AuthorizationService(_currentUserMock.Object);

        // Act
        var result = authorizationService.EnsureOwner(userId);

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void EnsureOwner_WhenUserIsNotOwner_ReturnsFailure()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        _currentUserMock.Setup(u => u.UserId).Returns(userId);

        var authorizationService = new AuthorizationService(_currentUserMock.Object);

        // Act
        var result = authorizationService.EnsureOwner(otherUserId);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal("Authorization.Unauthorized", result.Error.Code);
    }
}
