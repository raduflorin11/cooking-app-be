using SharedKernel;

namespace Application.Common.Authorization;

public static class AuthorizationErrors
{
    public static Error Unauthorized() =>
        Error.Unauthorized(
            code: "Authorization.Unauthorized",
            description: "You are not authorized to perform this action.");
}
