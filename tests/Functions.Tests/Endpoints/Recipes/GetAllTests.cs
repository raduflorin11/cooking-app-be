using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.GetAll;
using Functions.Endpoints.Recipes;
using Functions.Tests.Common;
using Functions.Tests.Common.Builders;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SharedKernel;

namespace Functions.Tests.Endpoints.Recipes;

public class GetAllTests
{
    private readonly Mock<IQueryHandler<GetAllRecipesQuery, List<RecipeResponse>>> _handlerMock;
    private readonly GetAll _endpoint;

    public GetAllTests()
    {
        _handlerMock = new Mock<IQueryHandler<GetAllRecipesQuery, List<RecipeResponse>>>();
        _endpoint = new GetAll(_handlerMock.Object);
    }

    [Fact]
    public async Task Functions_Run_WhenHandlerReturnsRecipes_ReturnsOk()
    {
        // Arrange
        var recipeOne = RecipeResponseBuilder.CreateDefault();
        var recipeTwo = RecipeResponseBuilder.CreateDefault();
        var response = RecipeResponseBuilder.CreateList(recipeOne, recipeTwo);

        _handlerMock
            .Setup(h => h.Handle(It.IsAny<GetAllRecipesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(response));

        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.ExecuteAsync(httpRequest, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedRecipes = Assert.IsType<List<RecipeResponse>>(okResult.Value);
        Assert.Equal(2, returnedRecipes.Count);
    }

    [Fact]
    public async Task Functions_Run_WhenHandlerReturnsNoRecipes_ReturnsOk()
    {
        // Arrange
        var response = RecipeResponseBuilder.CreateList();
        _handlerMock
            .Setup(h => h.Handle(It.IsAny<GetAllRecipesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result.Success(response));
        var httpRequest = HttpHelper.CreateRequest();

        // Act
        var result = await _endpoint.ExecuteAsync(httpRequest, CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var returnedRecipes = Assert.IsType<List<RecipeResponse>>(okResult.Value);
        Assert.Empty(returnedRecipes);
    }
}
