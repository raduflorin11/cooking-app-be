using Functions.Endpoints.Users;

namespace Functions.Tests.Common.Builders;

public sealed class RegisterRequestBuilder
{
    private string _email = "test@test.com";
    private string _username = "testuser";
    private string _password = "Password123!";

    public RegisterRequestBuilder WithEmail(string email) { _email = email; return this; }
    public RegisterRequestBuilder WithUsername(string username) { _username = username; return this; }
    public RegisterRequestBuilder WithPassword(string password) { _password = password; return this; }

    public Register.RegisterRequest Build() => new(_email, _username, _password);

    public static Register.RegisterRequest CreateDefault() => new RegisterRequestBuilder().Build();
}
