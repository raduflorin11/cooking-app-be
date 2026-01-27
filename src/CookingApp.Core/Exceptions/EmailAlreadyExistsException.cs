namespace CookingApp.Core.Exceptions;

public class EmailAlreadyExistsException : DomainException
{
    public EmailAlreadyExistsException()
        : base($"The email is already registered.")
    {
    }
    public EmailAlreadyExistsException(string email)
    : base($"Email '{email}' is already registered.") { }
}
