using Application.Abstractions.Authentication;
using Application.Abstractions.Authorization;
using Application.Common.Authorization;
using SharedKernel;

namespace Infrastructure.Authorization;

internal sealed class AuthorizationService : IAuthorizationService
{
    private readonly IUserContext _currentUser;
    public AuthorizationService(IUserContext currentUser)
    {
        _currentUser = currentUser;
    }
    public Result EnsureOwner(Guid resourceOwnerId)
    {
        var currentUserId = _currentUser.UserId;

        if (currentUserId == resourceOwnerId)
        {
            return Result.Success();
        }

        return Result.Failure(AuthorizationErrors.Unauthorized());
    }
}
