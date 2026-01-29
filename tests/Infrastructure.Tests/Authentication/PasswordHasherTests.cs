using Infrastructure.Authentication;
using Xunit;

namespace Infrastructure.Tests.Authentication;

public class PasswordHasherTests
{
    private readonly PasswordHasher _passwordHasher = new();

    [Fact]
    public void Hash_WithValidPassword_ReturnsHashedPassword()
    {
        // Arrange
        string password = "MySecurePassword123!";

        // Act
        string hash = _passwordHasher.Hash(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.NotEqual(password, hash);
    }

    [Fact]
    public void Hash_SamePasswordProducesDifferentHashes()
    {
        // Arrange
        string password = "MySecurePassword123!";

        // Act
        string hash1 = _passwordHasher.Hash(password);
        string hash2 = _passwordHasher.Hash(password);

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Hash_WithEmptyPassword_ReturnsHashedPassword()
    {
        // Arrange
        string password = string.Empty;

        // Act
        string hash = _passwordHasher.Hash(password);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
    }

    [Fact]
    public void Verify_WithCorrectPassword_ReturnsTrue()
    {
        // Arrange
        string password = "MySecurePassword123!";
        string hash = _passwordHasher.Hash(password);

        // Act
        bool result = _passwordHasher.Verify(password, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Verify_WithIncorrectPassword_ReturnsFalse()
    {
        // Arrange
        string password = "MySecurePassword123!";
        string wrongPassword = "WrongPassword456!";
        string hash = _passwordHasher.Hash(password);

        // Act
        bool result = _passwordHasher.Verify(wrongPassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Verify_WithDifferentCasePassword_ReturnsFalse()
    {
        // Arrange
        string password = "MySecurePassword123!";
        string differentCasePassword = "mysecurepassword123!";
        string hash = _passwordHasher.Hash(password);

        // Act
        bool result = _passwordHasher.Verify(differentCasePassword, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Hash_CreatesProperFormat_WithSaltAndHash()
    {
        // Arrange
        string password = "TestPassword123!";

        // Act
        string hash = _passwordHasher.Hash(password);

        // Assert - Hash should contain format: hash-salt
        string[] parts = hash.Split('-');
        Assert.Equal(2, parts.Length);
        Assert.NotEmpty(parts[0]); // hash part
        Assert.NotEmpty(parts[1]); // salt part
    }

    [Theory]
    [InlineData("a")]
    [InlineData("short")]
    [InlineData("VeryLongPasswordWith!@#$%^&*()_+-=[]{}|;:',.<>?/`~")]
    public void HashAndVerify_WithVariousPasswordLengths_Works(string password)
    {
        // Act
        string hash = _passwordHasher.Hash(password);
        bool result = _passwordHasher.Verify(password, hash);

        // Assert
        Assert.True(result);
    }
}
