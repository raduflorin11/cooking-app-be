using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.GetById;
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

public sealed class GetById(IQueryHandler<GetRecipeByIdQuery, RecipeResponse> handler)
{
    // Register this function with a unique name to avoid collisions with other functions named "GetById"
    [Function("GetRecipeById")]
    [OpenApiOperation(operationId: "GetRecipeById", tags: ["Recipes"], Summary = "Get recipe by ID", Description = "Retrieves recipe details by their unique identifier. Requires authentication.")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid), Description = "The unique identifier of the recipe")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(RecipeResponse), Description = "The recipe details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorized - missing or invalid token")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.NotFound, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Recipe not found")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "recipes/{id:guid}")]
        HttpRequest req,
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetRecipeByIdQuery(id);

        Result<RecipeResponse> result = await handler.Handle(query, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new OkObjectResult(result.Value);
    }
}
