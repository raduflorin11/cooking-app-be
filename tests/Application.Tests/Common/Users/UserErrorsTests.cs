
using Application.Common.Users;
using SharedKernel;

namespace Application.Tests.Common.Users;

public class UserErrorsTests
{
    [Fact]
    public void NotFound_ReturnsNotFoundError()
    {
        var err = UserErrors.NotFound(Guid.NewGuid());
        Assert.Equal("User.NotFound", err.Code);
        Assert.Equal(ErrorType.NotFound, err.Type);
    }

    [Fact]
    public void Unauthorized_ReturnsFailure()
    {
        var err = UserErrors.Unauthorized();
        Assert.Equal("Users.Unauthorized", err.Code);
    }

    [Fact]
    public void EmailNotUnique_IsConflict()
    {
        Assert.Equal("User.EmailNotUnique", UserErrors.EmailNotUnique.Code);
    }
}
