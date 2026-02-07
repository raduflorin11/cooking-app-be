using SharedKernel;

namespace Application.Abstractions.Authorization;

public interface IAuthorizationService
{
    Result EnsureOwner(Guid resourceOwnerId, string? resourceName = null);
}
