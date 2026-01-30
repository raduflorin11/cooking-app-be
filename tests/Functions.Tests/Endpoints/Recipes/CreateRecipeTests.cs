using Application.Abstractions.Messaging;
using Application.Recipes.Create;
using Functions.Endpoints.Recipes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;
using System.Text;
using System.Text.Json;

namespace Functions.Tests.Endpoints.Recipes;

public class CreateRecipeTests
{
    private readonly Mock<ICommandHandler<CreateRecipeCommand, Guid>> _handlerMock;
    private readonly CreateRecipe _endpoint;

    public CreateRecipeTests()
    {
        _handlerMock = new Mock<ICommandHandler<CreateRecipeCommand, Guid>>();
        _endpoint = new CreateRecipe(_handlerMock.Object);
    }

    [Fact]
    public async Task Run_WithValidRequest_ReturnsRecipeId()
    {
        // Arrange
        var expectedRecipeId = Guid.NewGuid();
        var request = CreateValidRequest();
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(expectedRecipeId));

        var httpRequest = CreateHttpRequest(request);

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
        var request = CreateValidRequest();
        var validationError = new ValidationError(new[]
        {
            new Error("Title.Required", "Title is required", ErrorType.Validation)
        });
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(validationError));

        var httpRequest = CreateHttpRequest(request);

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
        var request = CreateValidRequest();
        var notFoundError = Error.NotFound("User.NotFound", "User was not found");
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<Guid>(notFoundError));

        var httpRequest = CreateHttpRequest(request);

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
        var request = CreateValidRequest();
        CreateRecipeCommand? capturedCommand = null;
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<CreateRecipeCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = CreateHttpRequest(request);

        // Act
        await _endpoint.Run(httpRequest, CancellationToken.None);

        // Assert
        Assert.NotNull(capturedCommand);
        Assert.Equal("Test Recipe", capturedCommand.Title);
        Assert.Equal("Test Description", capturedCommand.Description);
        Assert.Equal(2, capturedCommand.Instructions.Count);
        Assert.Equal(4, capturedCommand.Servings);
        Assert.Single(capturedCommand.Ingredients);
        Assert.Equal("Flour", capturedCommand.Ingredients[0].Name);
    }

    [Fact]
    public async Task Run_MapsIngredientsCorrectly()
    {
        // Arrange
        var request = new CreateRecipe.Request(
            "Recipe",
            "Description",
            new List<string> { "Step 1" },
            TimeSpan.FromMinutes(10),
            TimeSpan.FromMinutes(20),
            2,
            new List<CreateRecipe.IngredientRequest>
            {
                new("Flour", 200, "grams"),
                new("Sugar", 100, "grams"),
                new("Eggs", 2, "pieces")
            });
        
        CreateRecipeCommand? capturedCommand = null;
        
        _handlerMock
            .Setup(x => x.Handle(It.IsAny<CreateRecipeCommand>(), It.IsAny<CancellationToken>()))
            .Callback<CreateRecipeCommand, CancellationToken>((cmd, _) => capturedCommand = cmd)
            .ReturnsAsync(Result.Success(Guid.NewGuid()));

        var httpRequest = CreateHttpRequest(request);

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

    private static CreateRecipe.Request CreateValidRequest()
    {
        return new CreateRecipe.Request(
            "Test Recipe",
            "Test Description",
            new List<string> { "Step 1", "Step 2" },
            TimeSpan.FromMinutes(15),
            TimeSpan.FromMinutes(30),
            4,
            new List<CreateRecipe.IngredientRequest>
            {
                new("Flour", 500, "grams")
            });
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
