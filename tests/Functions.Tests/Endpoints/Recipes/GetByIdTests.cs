using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Common.Recipes;
using Application.Recipes.GetById;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Recipes;

public class GetByIdTests
{
    private readonly Mock<IQueryHandler<GetRecipeByIdQuery, RecipeResponse>> _handlerMock;
    private readonly GetById _endpoint;

    public GetByIdTests()
    {
        _handlerMock = new Mock<IQueryHandler<GetRecipeByIdQuery, RecipeResponse>>();
        _endpoint = new GetById(_handlerMock.Object);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsRecipe_ReturnsOk()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var response = new RecipeResponse 
        {
            Id = recipeId,
            Title = "Test Recipe",
            Description = "This is a test recipe.",
            Instructions = new List<string> { "Step 1", "Step 2" },
            Ingredients = new List<IngredientDto>(),
            PreparationTime = TimeSpan.FromMinutes(15),
            CookingTime = TimeSpan.FromMinutes(30),
            Servings = 4
        };

        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipeByIdQuery>(q => q.RecipeId == recipeId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(response));

        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedRecipe = Assert.IsType<RecipeResponse>(okResult.Value);
        Assert.Equal(response, returnedRecipe);
        Assert.Equal(response.Id, returnedRecipe.Id);
        Assert.Equal(response.Title, returnedRecipe.Title);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsNotFound_ReturnsNotFound()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var notFoundError = Error.NotFound("Recipe.NotFound", $"Recipe with ID '{recipeId}' was not found.");
        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipeByIdQuery>(q => q.RecipeId == recipeId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecipeResponse>(notFoundError));
        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(404, problemResult.StatusCode);
    }

    [Fact]
    public async Task Function_Run_WhenHandlerReturnsUnauthorised_ReturnsUnauthorized()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var unauthorizedError = Error.Unauthorized("Recipe.Unauthorized", "You are not authorized to access this recipe.");
        _handlerMock
            .Setup(h => h.Handle(It.Is<GetRecipeByIdQuery>(q => q.RecipeId == recipeId), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Failure<RecipeResponse>(unauthorizedError));
        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.Run(httpRequest, recipeId, CancellationToken.None);

        // Assert
        var problemResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(401, problemResult.StatusCode);
    }
}
