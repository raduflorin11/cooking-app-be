using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.GetForUser;
using Functions.Attributes;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.OpenApi.Models;
using SharedKernel;
using System.Net;

namespace Functions.Endpoints.Recipes;

[RequireAuth]
public sealed class GetForUser(IQueryHandler<GetRecipesForUserIdQuery, List<RecipeResponse>> handler)
{
    [Function("GetRecipesForUserId")]
    [OpenApiOperation(operationId: "GetRecipesForUserId", tags: ["Recipes"], Summary = "Get recipes for user", Description = "Retrieves a list of recipes created by the specified user. Requires authentication.")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid), Description = "The unique identifier of the recipe")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<RecipeResponse>), Description = "The list of recipes created by the user.")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorized - missing or invalid token.")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.NotFound, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "User not found.")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "users/{id:guid}/recipes")]
        HttpRequest req,
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetRecipesForUserIdQuery(id);

        Result<List<RecipeResponse>> result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new OkObjectResult(result.Value);
    }
}