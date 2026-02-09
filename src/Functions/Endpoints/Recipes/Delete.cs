using Application.Abstractions.Messaging;
using Application.Recipes.Delete;
using Functions.Attributes;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.OpenApi.Models;
using System.Net;

namespace Functions.Endpoints.Recipes;

[RequireAuth]
public sealed class Delete(ICommandHandler<DeleteRecipeCommand> handler)
{
    [Function("DeleteRecipe")]
    [OpenApiOperation(operationId: "DeleteRecipe", tags: ["Recipes"], Summary = "Delete a recipe", Description = "Deletes a recipe by its unique identifier. Requires authentication.")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiParameter(name: "id", In = ParameterLocation.Path, Required = true, Type = typeof(Guid), Description = "The recipe ID to be deleted.")]
    [OpenApiResponseWithoutBody(statusCode: HttpStatusCode.NoContent, Description = "Recipe deleted successfully.")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorized - missing or invalid token")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.NotFound, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Recipe not found")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "recipes/{id:guid}")]
        HttpRequest req,
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteRecipeCommand(id);

        var result = await handler.Handle(command, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new NoContentResult();
    }
}