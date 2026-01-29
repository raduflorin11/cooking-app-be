

using Application.Common.Users;

namespace Application.Tests.Common.Users;

public class UserResponseTests
{
    [Fact]
    public void UserResponse_IsInitOnlyProperties()
    {
        var id = Guid.NewGuid();
        var user = new UserResponse { Id = id, Email = "a@b.com", Username = "u" };

        Assert.Equal(id, user.Id);
        Assert.Equal("a@b.com", user.Email);
        Assert.Equal("u", user.Username);
    }
}
