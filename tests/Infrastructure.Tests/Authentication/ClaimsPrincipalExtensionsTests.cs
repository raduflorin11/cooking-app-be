using Infrastructure.Authentication;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
using Xunit;

namespace Infrastructure.Tests.Authentication;

public class ClaimsPrincipalExtensionsTests
{
    [Fact]
    public void GetUserId_WithValidUserIdClaim_ReturnsGuid()
    {
        // Arrange
        Guid expectedUserId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, expectedUserId.ToString())
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        // Act
        Guid result = principal.GetUserId();

        // Assert
        Assert.Equal(expectedUserId, result);
    }

    [Fact]
    public void GetUserId_WithoutUserIdClaim_ThrowsException()
    {
        // Arrange
        var identity = new ClaimsIdentity(new List<Claim>());
        var principal = new ClaimsPrincipal(identity);

        // Act & Assert
        Assert.Throws<ApplicationException>(() => principal.GetUserId());
    }

    [Fact]
    public void GetUserId_WithInvalidUserIdFormat_ThrowsException()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, "not-a-valid-guid")
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        // Act & Assert
        Assert.Throws<ApplicationException>(() => principal.GetUserId());
    }

    [Fact]
    public void GetUserId_WithNullPrincipal_ThrowsException()
    {
        // Arrange
        ClaimsPrincipal? principal = null;

        // Act & Assert
        Assert.Throws<ApplicationException>(() => principal.GetUserId());
    }

    [Fact]
    public void GetUserId_WithEmptyStringUserIdClaim_ThrowsException()
    {
        // Arrange
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, string.Empty)
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        // Act & Assert
        Assert.Throws<ApplicationException>(() => principal.GetUserId());
    }

    [Fact]
    public void GetUserId_WithMultipleClaims_ReturnsCorrectUserId()
    {
        // Arrange
        Guid expectedUserId = Guid.NewGuid();
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, expectedUserId.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, "test@example.com"),
            new Claim(ClaimTypes.Role, "Admin")
        };
        var identity = new ClaimsIdentity(claims);
        var principal = new ClaimsPrincipal(identity);

        // Act
        Guid result = principal.GetUserId();

        // Assert
        Assert.Equal(expectedUserId, result);
    }
}
