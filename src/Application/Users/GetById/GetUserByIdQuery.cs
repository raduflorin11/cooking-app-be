using Application.Abstractions.Messaging;
using Application.Common.Users;

namespace Application.Users.GetById;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;
