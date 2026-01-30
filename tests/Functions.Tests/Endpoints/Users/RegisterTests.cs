using Application.Abstractions.Messaging;
using Application.Users.Register;
using Functions.Endpoints.Users;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;
using System.Text;
using System.Text.Json;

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
        var request = new Register.Request("test@test.com", "testuser", "Password123!");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedUserId));

        var httpRequest = CreateHttpRequest(request);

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
        var request = new Register.Request("invalid-email", "testuser", "weak");
        var validationError = new ValidationError(new[]
        {
            new Error("Email.Invalid", "Email is invalid", ErrorType.Validation)
        });
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(validationError));

        var httpRequest = CreateHttpRequest(request);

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
        var request = new Register.Request("existing@test.com", "testuser", "Password123!");
        var conflictError = Error.Conflict("User.EmailNotUnique", "Email already exists");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(conflictError));

        var httpRequest = CreateHttpRequest(request);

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
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Body = new MemoryStream(Encoding.UTF8.GetBytes("null"));
        httpContext.Request.ContentType = "application/json";

        // Act
        var result = await _endpoint.Run(httpContext.Request, CancellationToken.None);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid request body", badRequest.Value);
    }

    [Fact]
    public async Task Run_CallsHandlerWithCorrectCommand()
    {
        // Arrange
        var request = new Register.Request("test@test.com", "testuser", "Password123!");
        RegisterUserCommand? capturedCommand = null;
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<RegisterUserCommand>(), It.IsAny<CancellationToken>()))
            .Callback<RegisterUserCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = CreateHttpRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal("test@test.com", capturedCommand.Email);
        Assert.Equal("testuser", capturedCommand.Username);
        Assert.Equal("Password123!", capturedCommand.Password);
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
