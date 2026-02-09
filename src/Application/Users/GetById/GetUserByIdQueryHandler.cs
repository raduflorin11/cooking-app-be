using Application.Abstractions.Authorization;
using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Application.Common.Users;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Users.GetById;

internal sealed class GetUserByIdQueryHandler(IApplicationDbContext context, IAuthorizationService authorizationService)
    : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    public async Task<Result<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var authorizationResult = authorizationService.EnsureOwner(request.UserId);

        if (authorizationResult.IsFailure)
        {
            return Result.Failure<UserResponse>(authorizationResult.Error);
        }

        UserResponse? user = await context.Users
            .Where(u => u.Id == request.UserId)
            .Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (user == null)
        {
            return Result.Failure<UserResponse>(UserErrors.NotFound(request.UserId));
        }

        return user;
    }
}
