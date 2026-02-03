
using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.GetAll;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.OpenApi.Models;
using System.ComponentModel;
using System.Net;

namespace Functions.Endpoints.Recipes;

public sealed class GetAll(IQueryHandler<GetAllRecipesQuery, List<RecipeResponse>> handler)
{
    // Register this function with a unique name so it doesn't collide with other "GetById" functions
    [Function("GetAllRecipes")]
    [OpenApiOperation(operationId: "GetAllRecipes", tags: ["Recipes"], Summary = "Get all recipes", Description = "Returns all the recipes from the database. Requires authentication")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiResponseWithBody(statusCode:HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<RecipeResponse>), Description = "The list of recipes")]
    [OpenApiResponseWithBody(statusCode:HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorised = missing or invalid token")]
    public async Task<IActionResult> ExecuteAsync(
        [HttpTrigger(AuthorizationLevel.User, "get", Route = "recipes")]
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        var query = new GetAllRecipesQuery();

        var result = await handler.Handle(query, cancellationToken);

        return new OkObjectResult(result.Value);
    }
}
