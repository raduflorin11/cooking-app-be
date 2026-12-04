using Application.Abstractions.Messaging;
using Application.Common.Recipes;
using Application.Recipes.Update;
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
public sealed class Update(ICommandHandler<UpdateRecipeCommand, RecipeResponse> handler)
{
    public sealed record UpdateRecipeRequest(
        Guid Id,
        string? Title,
        string? Description,
        List<string>? Instructions,
        List<IngredientRequest>? Ingredients,
        TimeSpan? PreparationTime,
        TimeSpan? CookingTime,
        int? Servings);

    public sealed record IngredientRequest(Guid? Id, string? Name, decimal? Quantity, string? Unit);

    [Function("UpdateRecipe")]
    [OpenApiOperation(operationId: "Update", tags: ["Recipes"], Summary = "Update an existing recipe", Description = "Updates an existing recipe for the authenticated user.")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(UpdateRecipeRequest), Required = true, Description = "Updated recipe details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(RecipeResponse), Description = "The updated recipe details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Invalid request")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorized - missing or invalid token")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "patch", Route = "recipes/{id:guid}")]
        HttpRequest req,
        Guid id,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<UpdateRecipeRequest>(cancellationToken);

        if (request is null)
        {
            return new BadRequestObjectResult("Invalid request body");
        }

        if (request.Id != id)
        {
            return new BadRequestObjectResult("Route ID does not match request body ID");
        }

        var command = new UpdateRecipeCommand(
            RecipeId: request.Id,
            Title: request.Title,
            Description: request.Description,
            Instructions: request.Instructions,
            Ingredients: request.Ingredients?
                .Select(i => new UpdateIngredientDto(i.Id, i.Name, i.Quantity, i.Unit))
                .ToList(),
            PreparationTime: request.PreparationTime,
            CookingTime: request.CookingTime,
            Servings: request.Servings);

        Result<RecipeResponse> result = await handler.Handle(command, cancellationToken);

        if (result.IsSuccess)
        {
            return new OkObjectResult(result.Value);
        }

        return CustomResults.Problem(result);
    }
}
