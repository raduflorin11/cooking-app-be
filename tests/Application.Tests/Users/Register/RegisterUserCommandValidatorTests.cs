using Application.Users.Register;
using Xunit;

namespace Application.Tests.Users.Register;

public class RegisterUserCommandValidatorTests
{
    [Fact]
    public void Validate_WithValidCommand_Passes()
    {
        var validator = new RegisterUserCommandValidator();

        var result = validator.Validate(new RegisterUserCommand("user@test.com", "username", "P@ssw0rd!"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithInvalidCommand_Fails()
    {
        var validator = new RegisterUserCommandValidator();

        var result = validator.Validate(new RegisterUserCommand("bad-email", "us", "weak"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
        Assert.Contains(result.Errors, e => e.PropertyName == "Username");
        Assert.Contains(result.Errors, e => e.PropertyName == "Password");
    }
}
