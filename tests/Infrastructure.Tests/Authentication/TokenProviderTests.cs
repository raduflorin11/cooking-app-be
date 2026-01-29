using Domain.Entities;
using Infrastructure.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Moq;
using System.Security.Claims;
using System.Text;
using Xunit;

namespace Infrastructure.Tests.Authentication;

public class TokenProviderTests
{
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly TokenProvider _tokenProvider;
    private const string ValidSecret = "this-is-a-very-long-secret-key-for-testing-jwt-tokens-purposes-only";
    private const string ValidIssuer = "TestIssuer";
    private const string ValidAudience = "TestAudience";
    private const int ValidExpirationMinutes = 60;

    public TokenProviderTests()
    {
        _configurationMock = new Mock<IConfiguration>();
        SetupValidConfiguration();
        _tokenProvider = new TokenProvider(_configurationMock.Object);
    }

    private void SetupValidConfiguration()
    {
        _configurationMock.Setup(x => x["Jwt:Secret"])
            .Returns(ValidSecret);
        _configurationMock.Setup(x => x["Jwt:Issuer"])
            .Returns(ValidIssuer);
        _configurationMock.Setup(x => x["Jwt:Audience"])
            .Returns(ValidAudience);
        _configurationMock
            .Setup(x => x.GetSection(It.Is<string>(s => s == "Jwt:ExpirationInMinutes")))
            .Returns(new ConfigurationSectionMock(ValidExpirationMinutes.ToString()));
    }

    [Fact]
    public void CreateToken_WithValidUser_ReturnsValidJwt()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hash"
        };

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        Assert.NotNull(token);
        Assert.NotEmpty(token);
        Assert.True(IsValidJwt(token));
    }

    [Fact]
    public void CreateToken_TokenContainsUserIdClaim()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hash"
        };

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        var claims = DecodeToken(token);
        Assert.NotNull(claims);
        Assert.Contains(claims, c => c.Type == JwtRegisteredClaimNames.Sub && c.Value == userId.ToString());
    }

    [Fact]
    public void CreateToken_TokenContainsEmailClaim()
    {
        // Arrange
        string email = "test@example.com";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Username = "testuser",
            PasswordHash = "hash"
        };

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        var claims = DecodeToken(token);
        Assert.NotNull(claims);
        Assert.Contains(claims, c => c.Type == JwtRegisteredClaimNames.Email && c.Value == email);
    }

    [Fact]
    public void CreateToken_WithDifferentUsers_CreatesDifferentTokens()
    {
        // Arrange
        var user1 = new User
        {
            Id = Guid.NewGuid(),
            Email = "user1@example.com",
            Username = "user1",
            PasswordHash = "hash"
        };

        var user2 = new User
        {
            Id = Guid.NewGuid(),
            Email = "user2@example.com",
            Username = "user2",
            PasswordHash = "hash"
        };

        // Act
        string token1 = _tokenProvider.CreateToken(user1);
        string token2 = _tokenProvider.CreateToken(user2);

        // Assert
        Assert.NotEqual(token1, token2);
    }

    [Fact]
    public void CreateToken_TokenHasCorrectIssuer()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hash"
        };

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        var handler = new JsonWebTokenHandler();
        var jwtToken = handler.ReadJsonWebToken(token);
        Assert.Equal(ValidIssuer, jwtToken.Issuer);
    }

    [Fact]
    public void CreateToken_TokenHasCorrectAudience()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hash"
        };

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        var handler = new JsonWebTokenHandler();
        var jwtToken = handler.ReadJsonWebToken(token);
        Assert.Contains(ValidAudience, jwtToken.Audiences);
    }

    [Fact]
    public void CreateToken_TokenHasExpirationTime()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hash"
        };

        var beforeCreation = DateTime.UtcNow;

        // Act
        string token = _tokenProvider.CreateToken(user);

        // Assert
        var handler = new JsonWebTokenHandler();
        var jwtToken = handler.ReadJsonWebToken(token);
        Assert.True(jwtToken.ValidTo > beforeCreation);
    }

    private bool IsValidJwt(string token)
    {
        try
        {
            var handler = new JsonWebTokenHandler();
            var result = handler.ReadJsonWebToken(token);
            return result != null;
        }
        catch
        {
            return false;
        }
    }

    private IEnumerable<Claim>? DecodeToken(string token)
    {
        try
        {
            var handler = new JsonWebTokenHandler();
            var jwtToken = handler.ReadJsonWebToken(token);
            return jwtToken?.Claims;
        }
        catch
        {
            return null;
        }
    }

    private class ConfigurationSectionMock : IConfigurationSection
    {
        private readonly string _value;

        public ConfigurationSectionMock(string value) => _value = value;

        public string? this[string key] { get => null; set { } }
        public string Key => "Jwt:ExpirationInMinutes";
        public string Path => "Jwt:ExpirationInMinutes";
        public string? Value { get => _value; set { } }
        public IConfigurationSection GetSection(string key) => this;
        public IEnumerable<IConfigurationSection> GetChildren() => [];
        public IChangeToken GetReloadToken() => new NullChangeToken();
    }

    private class NullChangeToken : IChangeToken
    {
        public bool HasChanged => false;
        public bool ActiveChangeCallbacks => false;
        public IDisposable RegisterChangeCallback(Action<object?> callback, object? state) => new NullDisposable();
    }

    private class NullDisposable : IDisposable
    {
        public void Dispose() { }
    }
}
