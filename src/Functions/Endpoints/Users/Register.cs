using Application.Abstractions.Messaging;
using Application.Users.Register;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using SharedKernel;
using System.Net;

namespace Functions.Endpoints.Users;

public sealed class Register(ICommandHandler<RegisterUserCommand, Guid> handler)
{
    public sealed record RegisterRequest(string Email, string Username, string Password);

    [Function(nameof(Register))]
    [OpenApiOperation(operationId: "RegisterUser", tags: ["Users"], Summary = "Register a new user", Description = "Creates a new user account with the provided credentials")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(RegisterRequest), Required = true, Description = "User registration details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(Guid), Description = "The ID of the newly created user")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Invalid request")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "users/register")] 
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<RegisterRequest>(cancellationToken);

        if (request is null)
        {
            return new BadRequestObjectResult("Invalid request body");
        }

        var command = new RegisterUserCommand(
            Email: request.Email,
            Username: request.Username,
            Password: request.Password);

        Result<Guid> result = await handler.Handle(command, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new OkObjectResult(result.Value);
    }
}
