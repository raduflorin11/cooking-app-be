using Infrastructure.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;
using Moq;
using System.Security.Claims;
using Xunit;

namespace Infrastructure.Tests.Authentication;

public class UserContextTests
{
    private readonly Mock<IHttpContextAccessor> _httpContextAccessorMock;
    private readonly UserContext _userContext;

    public UserContextTests()
    {
        _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
        _userContext = new UserContext(_httpContextAccessorMock.Object);
    }

    [Fact]
    public void UserId_WithValidUser_ReturnsUserIdFromContext()
    {
        // Arrange
        Guid expectedUserId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, expectedUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(x => x.User).Returns(principal);

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        // Act
        Guid result = _userContext.UserId;

        // Assert
        Assert.Equal(expectedUserId, result);
    }

    [Fact]
    public void UserId_WhenHttpContextIsNull_ThrowsUserContextUnavailableException()
    {
        // Arrange
        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns((HttpContext?)null);

        // Act & Assert
        Assert.Throws<UserContextUnavailableException>(() => _userContext.UserId);
    }

    [Fact]
    public void UserId_WhenUserHasNoUserIdClaim_ThrowsApplicationException()
    {
        // Arrange
        var identity = new ClaimsIdentity(new List<Claim>());
        var principal = new ClaimsPrincipal(identity);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(x => x.User).Returns(principal);

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        // Act & Assert
        Assert.Throws<ApplicationException>(() => _userContext.UserId);
    }

    [Fact]
    public void UserId_WhenUserIsNull_ThrowsApplicationException()
    {
        // Arrange
        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(x => x.User).Returns((ClaimsPrincipal?)null);

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        // Act & Assert
        Assert.Throws<ApplicationException>(() => _userContext.UserId);
    }

    [Fact]
    public void UserId_WithValidUser_CanBeCalledMultipleTimes()
    {
        // Arrange
        Guid expectedUserId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, expectedUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        var httpContextMock = new Mock<HttpContext>();
        httpContextMock.Setup(x => x.User).Returns(principal);

        _httpContextAccessorMock.Setup(x => x.HttpContext).Returns(httpContextMock.Object);

        // Act
        Guid result1 = _userContext.UserId;
        Guid result2 = _userContext.UserId;

        // Assert
        Assert.Equal(expectedUserId, result1);
        Assert.Equal(expectedUserId, result2);
        Assert.Equal(result1, result2);
    }
}
