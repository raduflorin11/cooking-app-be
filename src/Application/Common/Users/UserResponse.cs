namespace Application.Common.Users;
public sealed record UserResponse
{
    public Guid Id { get; init; }

    public string Email { get; init; }

    public string Username { get; init; }
}

