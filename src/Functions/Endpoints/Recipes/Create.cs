using Application.Abstractions.Messaging;
using Application.Common.Ingredient;
using Application.Recipes.Create;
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
public sealed class Create(ICommandHandler<CreateRecipeCommand, Guid> handler)
{
    public sealed record CreateIngredientRequest(string Name, decimal Quantity, string Unit);

    public sealed record CreateRecipeRequest(
        string Title,
        string Description,
        List<string> Instructions,
        TimeSpan PreparationTime,
        TimeSpan CookingTime,
        int Servings,
        List<CreateIngredientRequest> Ingredients);

    [Function("CreateRecipe")]
    [OpenApiOperation(operationId: "Create", tags: ["Recipes"], Summary = "Create a new recipe", Description = "Creates a new recipe for the authenticated user")]
    [OpenApiSecurity("bearer_auth", SecuritySchemeType.Http, Scheme = OpenApiSecuritySchemeType.Bearer, BearerFormat = "JWT")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(CreateRecipeRequest), Required = true, Description = "Recipe details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(Guid), Description = "The ID of the newly created recipe")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Invalid request")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.Unauthorized, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Unauthorized - missing or invalid token")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "recipes")]
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<CreateRecipeRequest>(cancellationToken);

        if (request is null)
        {
            return new BadRequestObjectResult("Invalid request body");
        }

        var command = new CreateRecipeCommand(
            Title: request.Title,
            Description: request.Description,
            Instructions: request.Instructions,
            PreparationTime: request.PreparationTime,
            CookingTime: request.CookingTime,
            Servings: request.Servings,
            Ingredients: request.Ingredients
                .Select(i => new IngredientDto { Name = i.Name, Quantity = i.Quantity, Unit = i.Unit })
                .ToList());

        Result<Guid> result = await handler.Handle(command, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new OkObjectResult(result.Value);
    }
}
