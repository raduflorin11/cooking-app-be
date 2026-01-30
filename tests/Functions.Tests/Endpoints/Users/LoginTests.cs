using Application.Abstractions.Messaging;
using Application.Users.Login;
using Functions.Endpoints.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;
using System.Text;
using System.Text.Json;

namespace Functions.Tests.Endpoints.Users;

public class LoginTests
{
    private readonly Mock<ICommandHandler<LoginUserCommand, string>> _handlerMock;
    private readonly Login _endpoint;

    public LoginTests()
    {
        _handlerMock = new Mock<ICommandHandler<LoginUserCommand, string>>();
        _endpoint = new Login(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var expectedToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...";
        var request = new Login.Request("test@test.com", "Password123!");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedToken));

        var httpRequest = CreateHttpRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedToken, okResult.Value);
    }

    [Fact]
    public async Task Run_WithInvalidCredentials_ReturnsNotFound()
    {
        // Arrange
        var request = new Login.Request("wrong@test.com", "wrongpassword");
        var notFoundError = Error.NotFound("User.NotFoundByEmail", "User with the provided email was not found.");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<string>(notFoundError));

        var httpRequest = CreateHttpRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_CallsHandlerWithCorrectCommand()
    {
        // Arrange
        var request = new Login.Request("test@test.com", "Password123!");
        LoginUserCommand? capturedCommand = null;
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .Callback<LoginUserCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success("token"));

        var httpRequest = CreateHttpRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal("test@test.com", capturedCommand.Email);
        Assert.Equal("Password123!", capturedCommand.Password);
    }

    [Fact]
    public async Task Run_WithNullBody_ThrowsException()
    {
        // Arrange
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("null"));
        httpContext.Request.ContentType = "application/json";

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _endpoint.Run(httpContext.Request, CancellationToken.None));
    }

    private static HttpRequest CreateHttpRequest<T>(T body)
    {
        var json = JsonSerializer.Serialize(body, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        });
        
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes(json));
        httpContext.Request.ContentType = "application/json";
        
        return httpContext.Request;
    }
}
