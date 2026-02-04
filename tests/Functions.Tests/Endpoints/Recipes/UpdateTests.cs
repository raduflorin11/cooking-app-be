using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.Update;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;
using Xunit;

namespace Functions.Tests.Endpoints.Recipes;

public class UpdateTests
{
    private readonly Mock<ICommandHandler<UpdateRecipeCommand, RecipeResponse>> _handlerMock;
    private readonly Update _endpoint;

    public UpdateTests()
    {
        _handlerMock = new Mock<ICommandHandler<UpdateRecipeCommand, RecipeResponse>>();
        _endpoint = new Update(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidRequest_ReturnsUpdatedRecipe()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder().WithId(recipeId).Build();
        var response = RecipeResponseBuilder.CreateWithId(recipeId);
        _handlerMock
            .Setup(h => h.Handle(It.IsAny<UpdateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(response));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, request.Id, CancellationToken.None);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<RecipeResponse>(ok.Value);
        Assert.Equal(response.Id, returned.Id);
    }

    [Fact]
    public async Task Run_WhenHandlerReturnsNotFound_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder().WithId(recipeId).Build();
        var notFoundError = Error.NotFound("Recipe.NotFound", $"Recipe with ID '{recipeId}' was not found.");
        _handlerMock
            .Setup(h => h.Handle(It.IsAny<UpdateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecipeResponse>(notFoundError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, request.Id, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(404, problemResult.StatusCode);
    }

    [Fact]
    public async Task Run_WhenHandlerReturnsValidationFailure_ReturnsBadRequest()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder().WithId(recipeId).Build();
        var validation = new ValidationError(new[] { Error.Failure("Ingredient.Name", "Required") });
        _handlerMock
            .Setup(h => h.Handle(It.IsAny<UpdateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecipeResponse>(validation));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, request.Id, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(400, problemResult.StatusCode);
    }

    [Fact]
    public async Task Run_WhenHandlerReturnsUnauthorised_ReturnsUnauthorized()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder().WithId(recipeId).Build();
        var unauthorizedError = Error.Unauthorized("Recipe.Unauthorized", "You are not authorized to access this recipe.");
        _handlerMock
            .Setup(h => h.Handle(It.IsAny<UpdateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecipeResponse>(unauthorizedError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, request.Id, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(401, problemResult.StatusCode);
    }

    [Fact]
    public async Task Run_WithNullBody_ReturnsBadRequest()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var httpRequest = HttpHelper.CreateRequestFromJson("null");

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Invalid request body", badRequest.Value);
    }

    [Fact]
    public async Task Run_WhenBodyIdDoesNotMatchRoute_ReturnsBadRequest()
    {
        // Arrange
        var routeId = Guid.NewGuid();
        var bodyId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder().WithId(bodyId).Build();
        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, routeId, CancellationToken.None);

        // Assert
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Route ID does not match request body ID", badRequest.Value);
    }

    [Fact]
    public async Task Run_CallsHandlerWithCorrectCommand()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new UpdateRecipeRequestBuilder()
            .WithId(recipeId)
            .WithTitle("Updated Title")
            .WithDescription("Updated Description")
            .WithServings(6)
            .WithInstructions(new List<string> { "Step A", "Step B" })
            .WithIngredients(new List<Update.IngredientRequest>
            {
                new(null, "Sugar", 100, "grams")
            })
            .Build();

        UpdateRecipeCommand? capturedCommand = null;

        _handlerMock
            .Setup(h => h.Handle(It.IsAny<UpdateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<UpdateRecipeCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(RecipeResponseBuilder.CreateWithId(recipeId)));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal(request.Id, capturedCommand.RecipeId);
        Assert.Equal(request.Title, capturedCommand.Title);
        Assert.Equal(request.Description, capturedCommand.Description);
        Assert.Equal(request.Servings, capturedCommand.Servings);
        Assert.Equal(request.Instructions.Count, capturedCommand.Instructions.Count);
        Assert.Equal(request.Ingredients.Count, capturedCommand.Ingredients.Count);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result);
        var returned = Assert.IsType<RecipeResponse>(ok.Value);
        Assert.Equal(recipeId, returned.Id);
    }
}
