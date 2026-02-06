using Application.Abstractions.Messaging;
using Application.Recipes.Delete;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Recipes;

public class DeleteTests
{
    private readonly Mock<ICommandHandler<DeleteRecipeCommand>> _handlerMock;
    private readonly Delete _endpoint;

    public DeleteTests()
    {
        _handlerMock = new Mock<ICommandHandler<DeleteRecipeCommand>>();
        _endpoint = new Delete(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidRequest_DeletesRecipe()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<DeleteRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success());
        var httpRequest = HttpHelper.CreateRequest();
        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);
        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Run_WithNotFoundError_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var notFoundError = Error.NotFound("Recipe.NotFound", $"Recipe with ID '{recipeId}' was not found.");
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<DeleteRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure(notFoundError));
        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        var notFoundResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, notFoundResult.StatusCode);
        var problemDetails = Assert.IsType<ProblemDetails>(notFoundResult.Value);
        Assert.Equal(notFoundError.Code, problemDetails.Title);
        Assert.Equal(notFoundError.Description, problemDetails.Detail);
    }
}
