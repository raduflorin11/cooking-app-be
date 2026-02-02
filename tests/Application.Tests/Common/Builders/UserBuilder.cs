using Domain.Entities;

namespace Application.Tests.Common.Builders;

public class UserBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _email = "test@example.com";
    private string _username = "username";
    private string _passwordHash = "password";
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _updatedAt = DateTime.UtcNow;

    public UserBuilder WithId(Guid id) { _id = id; return this; }

    public UserBuilder WithEmail(string email) { _email = email; return this; }

    public UserBuilder WithUsername(string username) { _username = username; return this; }

    public UserBuilder WithPassword(string password) { _passwordHash = password; return this; }

    public UserBuilder WithCreatedAt(DateTime createdAt) { _createdAt = createdAt; return this; }

    public User Build()
    {
        return new User
        {
            Id = _id,
            Email = _email,
            Username = _username,
            PasswordHash = _passwordHash,
            CreatedAt = _createdAt,
            UpdatedAt = _updatedAt
        };
    }

    public static User CreateDefault() => new UserBuilder().Build();

    public static User CreateWithId(Guid id) => new UserBuilder().WithId(id).Build();

    public static User CreateWithEmail(string email) => new UserBuilder().WithEmail(email).Build();
}
