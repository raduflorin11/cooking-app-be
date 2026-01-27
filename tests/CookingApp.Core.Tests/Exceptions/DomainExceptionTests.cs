using CookingApp.Core.Exceptions;

namespace CookingApp.Core.Tests.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void DomainException_CanBeCreated_WithMessage()
    {
        var message = "This is a domain exception.";
        var exception = new DomainException(message);
        Assert.NotNull(exception);
        Assert.Equal(message, exception.Message);
    }
}
