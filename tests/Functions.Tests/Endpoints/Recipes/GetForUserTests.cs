using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.GetForUser;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Recipes;

public class GetForUserTests
{
    private readonly Mock<IQueryHandler<GetRecipesForUserIdQuery, List<RecipeResponse>>> _handlerMock;
    private readonly GetForUser _endpoint;

    public GetForUserTests()
    {
        _handlerMock = new Mock<IQueryHandler<GetRecipesForUserIdQuery, List<RecipeResponse>>>();
        _endpoint = new GetForUser(_handlerMock.Object);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsRecipes_ReturnsOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var response = RecipeResponseBuilder.CreateList(
            RecipeResponseBuilder.CreateDefault(),
            RecipeResponseBuilder.CreateDefault()
        );

        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipesForUserIdQuery>(q => q.UserId == userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedRecipes = Assert.IsType<List<RecipeResponse>>(okResult.Value);
        Assert.Equal(response.Count, returnedRecipes.Count);
        Assert.Equal(response[0].Id, returnedRecipes[0].Id);
        Assert.Equal(response[1].Title, returnedRecipes[1].Title);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsNotFound_ReturnsNotFound()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var notFoundError = Error.NotFound("User.NotFound", $"User with ID '{userId}' was not found.");

        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipesForUserIdQuery>(q => q.UserId == userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<List<RecipeResponse>>(notFoundError));

        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(404, problemResult.StatusCode);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsUnauthorized_ReturnsUnauthorized()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var unauthorizedError = Error.Unauthorized("Unauthorized", "Missing or invalid token.");
        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipesForUserIdQuery>(q => q.UserId == userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<List<RecipeResponse>>(unauthorizedError));
        var httpRequest = HttpHelper.CreateRequest();
        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(401, problemResult.StatusCode);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsEmptyList_ReturnsOk()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var response = RecipeResponseBuilder.CreateList();

        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipesForUserIdQuery>(q => q.UserId == userId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, userId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedRecipes = Assert.IsType<List<RecipeResponse>>(okResult.Value);
        Assert.Empty(returnedRecipes);
    }
}
