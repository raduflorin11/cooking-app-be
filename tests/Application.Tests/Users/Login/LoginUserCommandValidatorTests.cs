using Application.Users.Login;
using Xunit;

namespace Application.Tests.Users.Login;

public class LoginUserCommandValidatorTests
{
    [Fact]
    public void Validate_WithValidCommand_Passes()
    {
        var validator = new LoginUserCommandValidator();

        var result = validator.Validate(new LoginUserCommand("user@test.com", "password"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_WithInvalidCommand_Fails()
    {
        var validator = new LoginUserCommandValidator();

        var result = validator.Validate(new LoginUserCommand(string.Empty, string.Empty));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Email");
        Assert.Contains(result.Errors, e => e.PropertyName == "Password");
    }
}
