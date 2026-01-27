using CookingApp.Core.Exceptions;

namespace CookingApp.Core.Tests.Exceptions;

public class EmailAlreadyExistsExceptionTests
{
    [Fact]
    public void EmailAlreadyExistsException_CanBeCreated_WithEmail()
    {
        var email = "test@abc.com";
        var exception = new EmailAlreadyExistsException(email);
        Assert.NotNull(exception);
        Assert.Equal($"Email '{email}' is already registered.", exception.Message);

    }

    [Fact]
    public void EmailAlreadyExistsException_InheritsFrom_DomainException()
    {
        var exception = new EmailAlreadyExistsException();
        Assert.IsType<EmailAlreadyExistsException>(exception);
        Assert.IsAssignableFrom<DomainException>(exception);
    }
}