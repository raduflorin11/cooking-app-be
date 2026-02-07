using Application.Abstractions.Messaging;
using Application.Users.Register;
using Functions.Endpoints.Users;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Users;

public class RegisterTests
{
    private readonly Mock<ICommandHandler<RegisterUserCommand, Guid>> _handlerMock;
    private readonly Register _endpoint;

    public RegisterTests()
    {
        _handlerMock = new Mock<ICommandHandler<RegisterUserCommand, Guid>>();
        _endpoint = new Register(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidRequest_ReturnsOkWithUserId()
    {
        // Arrange
        var expectedUserId = Guid.NewGuid();
        var request = RegisterRequestBuilder.CreateDefault();

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedUserId));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedUserId, okResult.Value);
    }

    [Fact]
    public async Task Run_WithValidationError_ReturnsProblemDetails()
    {
        // Arrange
        var request = new RegisterRequestBuilder()
            .WithEmail("invalid-email")
            .WithPassword("weak")
            .Build();
        var validationError = new ValidationError(new[]
        {
            new Error("Email.Invalid", "Email is invalid", ErrorType.Validation)
        });

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(validationError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_WithDuplicateEmail_ReturnsConflict()
    {
        // Arrange
        var request = new RegisterRequestBuilder()
            .WithEmail("existing@test.com")
            .Build();
        var conflictError = Error.Conflict("User.EmailNotUnique", "Email already exists");

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(conflictError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status409Conflict, objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_WithNullBody_ReturnsBadRequest()
    {
        // Arrange
        var httpRequest = HttpHelper.CreateRequestFromJson("null");

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid request body", badRequest.Value);
    }

    [Fact]
    public async Task Run_CallsHandlerWithCorrectCommand()
    {
        // Arrange
        var request = RegisterRequestBuilder.CreateDefault();
        RegisterUserCommand? capturedCommand = null;

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .Callback<RegisterUserCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal(request.Email, capturedCommand.Email);
        Assert.Equal(request.Username, capturedCommand.Username);
        Assert.Equal(request.Password, capturedCommand.Password);
    }
}
