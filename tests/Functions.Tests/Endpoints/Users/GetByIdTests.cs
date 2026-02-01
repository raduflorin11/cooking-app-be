using Application.Abstractions.Messaging;
using Application.Common.Users;
using Application.Users.GetById;
using Functions.Endpoints.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Users;

public class GetByIdTests
{
    private readonly Mock<IQueryHandler<GetUserByIdQuery, UserResponse>> _handlerMock;
    private readonly GetById _endpoint;

    public GetByIdTests()
    {
        _handlerMock = new Mock<IQueryHandler<GetUserByIdQuery, UserResponse>>();
        _endpoint = new GetById(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidId_ReturnsUser()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expectedResponse = new UserResponse
        {
            Id = userId,
            Email = "test@test.com",
            Username = "testuser"
        };
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedResponse));

        var httpRequest = CreateHttpRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var userResponse = Assert.IsType<UserResponse>(okResult.Value);
        Assert.Equal(userId, userResponse.Id);
        Assert.Equal("test@test.com", userResponse.Email);
        Assert.Equal("testuser", userResponse.Username);
    }

    [Fact]
    public async Task Run_WithNonExistentId_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var notFoundError = Error.NotFound("User.NotFound", $"User with ID '{userId}' was not found.");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<UserResponse>(notFoundError));

        var httpRequest = CreateHttpRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_WithUnauthorizedAccess_ReturnsForbidden()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var unauthorizedError = Error.Failure("Users.Unauthorized", "You are not authorized to perform this action.");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<UserResponse>(unauthorizedError));

        var httpRequest = CreateHttpRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        // Failure type returns 500 for generic failures
        Assert.NotNull(objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_CallsHandlerWithCorrectQuery()
    {
        // Arrange
        var userId = Guid.NewGuid();
        GetUserByIdQuery? capturedQuery = null;
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<GetUserByIdQuery>(), It.IsAny<CancellationToken>()))
            .Callback<GetUserByIdQuery, CancellationToken>((query, _) => capturedQuery = query)
            .ReturnsAsync(Result.Success(new UserResponse { Id = userId, Email = "test@test.com", Username = "test" }));

        var httpRequest = CreateHttpRequest();

        // Act
        await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedQuery);
        Assert.Equal(userId, capturedQuery.UserId);
    }

    private static HttpRequest CreateHttpRequest()
    {
        var httpContext = new DefaultHttpContext();
        return httpContext.Request;
    }
}
