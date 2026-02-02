using SharedKernel;

namespace Application.Common.Users;

public static class UserErrors
{
    public static Error NotFound(Guid userId) =>
        Error.NotFound(
            code: "User.NotFound",
            description: $"User with ID '{userId}' was not found.");
    public static Error Unauthorized() => Error.Unauthorized(
    "Users.Unauthorized",
    "You are not authorized to perform this action.");

    public static readonly Error EmailNotUnique = Error.Conflict(
        code: "User.EmailNotUnique",
        description: "The provided email is already in use by another user.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        code: "User.NotFoundByEmail",
        description: "User with the provided email was not found.");
}
