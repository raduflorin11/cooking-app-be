using Application.Common.Users;

namespace Functions.Tests.Common.Builders;

public sealed class UserResponseBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _email = "test@test.com";
    private string _username = "testuser";

    public UserResponseBuilder WithId(Guid id) { _id = id; return this; }
    public UserResponseBuilder WithEmail(string email) { _email = email; return this; }
    public UserResponseBuilder WithUsername(string username) { _username = username; return this; }

    public UserResponse Build()
    {
        return new UserResponse
        {
            Id = _id,
            Email = _email,
            Username = _username
        };
    }

    public static UserResponse CreateDefault() => new UserResponseBuilder().Build();
}
