using CookingApp.Core.Entities;

namespace CookingApp.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string CreateToken(User user);
}
