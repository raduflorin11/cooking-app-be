using Functions.Middleware;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using System.Security.Claims;

namespace Functions.Tests.Middleware;

public class JwtAuthenticationMiddlewareTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly Mock<ILogger<JwtAuthenticationMiddleware>> _loggerMock;
    private readonly JwtAuthenticationMiddleware _middleware;

    // Test JWT configuration
    private const string TestSecret = "super-secret-key-for-testing-purposes-at-least-32-characters-long";
    private const string TestIssuer = "TestIssuer";
    private const string TestAudience = "TestAudience";

    public JwtAuthenticationMiddlewareTests()
    {
        _configurationMock = new Mock<IConfiguration>();
        _loggerMock = new Mock<ILogger<JwtAuthenticationMiddleware>>();

        _configurationMock.Setup(x => x["Jwt:Secret"]).Returns(TestSecret);
        _configurationMock.Setup(x => x["Jwt:Issuer"]).Returns(TestIssuer);
        _configurationMock.Setup(x => x["Jwt:Audience"]).Returns(TestAudience);

        _middleware = new JwtAuthenticationMiddleware(_configurationMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void ValidateToken_WithValidToken_ReturnsClaimsPrincipal()
    {
        // Arrange
        var token = GenerateTestToken(Guid.NewGuid(), "test@test.com");

        // Act - Use reflection to access private method
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var result = validateMethod!.Invoke(_middleware, new object[] { token }) as ClaimsPrincipal;

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Identity?.IsAuthenticated);
    }

    [Fact]
    public void ValidateToken_WithInvalidToken_ReturnsNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var result = validateMethod!.Invoke(_middleware, new object[] { invalidToken }) as ClaimsPrincipal;

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WithMalformedToken_ReturnsNull()
    {
        // Arrange
        var malformedToken = "notavalidjwt";

        // Act
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var result = validateMethod!.Invoke(_middleware, new object[] { malformedToken }) as ClaimsPrincipal;

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WithExpiredToken_ReturnsNull()
    {
        // Arrange - Create a token that's already expired
        var expiredToken = GenerateExpiredToken(Guid.NewGuid(), "test@test.com");

        // Act
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var result = validateMethod!.Invoke(_middleware, new object[] { expiredToken }) as ClaimsPrincipal;

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WithWrongIssuer_ReturnsNull()
    {
        // Arrange
        var token = GenerateTestToken(Guid.NewGuid(), "test@test.com", issuer: "WrongIssuer");

        // Act
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

        var result = validateMethod!.Invoke(_middleware, new object[] { token }) as ClaimsPrincipal;

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ValidateToken_WhenSecretNotConfigured_ReturnsNull()
    {
        // Arrange
        var configMock = new Mock<IConfiguration>();
        configMock.Setup(x => x["Jwt:Secret"]).Returns((string?)null);
        
        var middleware = new JwtAuthenticationMiddleware(configMock.Object, _loggerMock.Object);
        var token = GenerateTestToken(Guid.NewGuid(), "test@test.com");

        // Act
        var validateMethod = typeof(JwtAuthenticationMiddleware)
            .GetMethod("ValidateToken", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        var result = validateMethod!.Invoke(middleware, new object[] { token }) as ClaimsPrincipal;

        // Assert
        Assert.Null(result);
    }

    private string GenerateTestToken(
        Guid userId, 
        string email, 
        int expiresInMinutes = 60, 
        string? issuer = null,
        string? audience = null)
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = System.Text.Encoding.UTF8.GetBytes(TestSecret);

        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email)
            }),
            Expires = DateTime.UtcNow.AddMinutes(expiresInMinutes),
            NotBefore = DateTime.UtcNow.AddMinutes(-1),
            Issuer = issuer ?? TestIssuer,
            Audience = audience ?? TestAudience,
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private string GenerateExpiredToken(Guid userId, string email)
    {
        var tokenHandler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
        var key = System.Text.Encoding.UTF8.GetBytes(TestSecret);

        var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email)
            }),
            Expires = DateTime.UtcNow.AddMinutes(-5), // Expired 5 minutes ago
            NotBefore = DateTime.UtcNow.AddMinutes(-10), // Started 10 minutes ago
            Issuer = TestIssuer,
            Audience = TestAudience,
            SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
