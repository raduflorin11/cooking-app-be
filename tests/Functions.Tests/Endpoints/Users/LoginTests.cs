using Application.Abstractions.Messaging;
using Application.Users.Login;
using Functions.Endpoints.Users;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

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
        var request = LoginRequestBuilder.CreateDefault();

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedToken));

        var httpRequest = HttpHelper.CreateRequest(request);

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
        var request = new LoginRequestBuilder()
            .WithEmail("wrong@test.com")
            .WithPassword("wrongpassword")
            .Build();
        var notFoundError = Error.NotFound("User.NotFoundByEmail", "User with the provided email was not found.");

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<string>(notFoundError));

        var httpRequest = HttpHelper.CreateRequest(request);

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
        var request = LoginRequestBuilder.CreateDefault();
        LoginUserCommand? capturedCommand = null;

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<LoginUserCommand>(), It.IsAny<CancellationToken>()))
            .Callback<LoginUserCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success("token"));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal(request.Email, capturedCommand.Email);
        Assert.Equal(request.Password, capturedCommand.Password);
    }

    [Fact]
    public async Task Run_WithNullBody_ThrowsException()
    {
        // Arrange
        var httpRequest = HttpHelper.CreateRequestFromJson("null");

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _endpoint.Run(httpRequest, CancellationToken.None));
    }
}
