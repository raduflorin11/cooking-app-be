using Functions.Endpoints.Users;

namespace Functions.Tests.Common.Builders;

public sealed class LoginRequestBuilder
{
    private string _email = "test@test.com";
    private string _password = "Password123!";

    public LoginRequestBuilder WithEmail(string email) { _email = email; return this; }
    public LoginRequestBuilder WithPassword(string password) { _password = password; return this; }

    public Login.Request Build() => new(_email, _password);

    public static Login.Request CreateDefault() => new LoginRequestBuilder().Build();
}
