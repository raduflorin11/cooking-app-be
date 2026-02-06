using Application.Abstractions.Messaging;
using Application.Recipes.Create;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Recipes;

public class CreateTests
{
    private readonly Mock<ICommandHandler<CreateRecipeCommand, Guid>> _handlerMock;
    private readonly Create _endpoint;

    public CreateTests()
    {
        _handlerMock = new Mock<ICommandHandler<CreateRecipeCommand, Guid>>();
        _endpoint = new Create(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidRequest_ReturnsRecipeId()
    {
        // Arrange
        var expectedRecipeId = Guid.NewGuid();
        var request = CreateRecipeRequestBuilder.CreateDefault();

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedRecipeId));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(expectedRecipeId, okResult.Value);
    }

    [Fact]
    public async Task Run_WithValidationError_ReturnsBadRequest()
    {
        // Arrange
        var request = CreateRecipeRequestBuilder.CreateDefault();
        var validationError = new ValidationError(new[]
        {
            new Error("Title.Required", "Title is required", ErrorType.Validation)
        });

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(validationError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
    }

    [Fact]
    public async Task Run_WithUnauthenticatedUser_ReturnsNotFound()
    {
        // Arrange
        var request = CreateRecipeRequestBuilder.CreateDefault();
        var notFoundError = Error.NotFound("User.NotFound", "User was not found");

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(notFoundError));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        var result = await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        var objectResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, objectResult.StatusCode);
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
        var request = CreateRecipeRequestBuilder.CreateDefault();
        CreateRecipeCommand? capturedCommand = null;

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<CreateRecipeCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal(request.Title, capturedCommand.Title);
        Assert.Equal(request.Description, capturedCommand.Description);
        Assert.Equal(request.Instructions.Count, capturedCommand.Instructions.Count);
        Assert.Equal(request.Servings, capturedCommand.Servings);
        Assert.Single(capturedCommand.Ingredients);
        Assert.Equal(request.Ingredients[0].Name, capturedCommand.Ingredients[0].Name);
    }

    [Fact]
    public async Task Run_MapsIngredientsCorrectly()
    {
        // Arrange
        var request = new CreateRecipeRequestBuilder()
            .WithTitle("Recipe")
            .WithDescription("Description")
            .WithInstructions(new List<string> { "Step 1" })
            .WithPreparationTime(TimeSpan.FromMinutes(10))
            .WithCookingTime(TimeSpan.FromMinutes(20))
            .WithServings(2)
            .WithIngredients(new List<Create.CreateIngredientRequest>
            {
                new("Flour", 200, "grams"),
                new("Sugar", 100, "grams"),
                new("Eggs", 2, "pieces")
            })
            .Build();

        CreateRecipeCommand? capturedCommand = null;

        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<CreateRecipeCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = HttpHelper.CreateRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal(3, capturedCommand.Ingredients.Count);

        Assert.Equal("Flour", capturedCommand.Ingredients[0].Name);
        Assert.Equal(200, capturedCommand.Ingredients[0].Quantity);
        Assert.Equal("grams", capturedCommand.Ingredients[0].Unit);

        Assert.Equal("Sugar", capturedCommand.Ingredients[1].Name);
        Assert.Equal("Eggs", capturedCommand.Ingredients[2].Name);
    }
}
