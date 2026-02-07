using Application.Abstractions.Messaging;
using Application.Users.Login;
using Functions.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using SharedKernel;
using System.Net;

namespace Functions.Endpoints.Users;

public sealed class Login(ICommandHandler<LoginUserCommand, string> handler)
{
    public sealed record LoginRequest(string Email, string Password);

    [Function(nameof(Login))]
    [OpenApiOperation(operationId: "LoginUser", tags: ["Users"], Summary = "Login a user", Description = "Authenticates a user and returns a JWT token")]
    [OpenApiRequestBody(contentType: "application/json", bodyType: typeof(LoginRequest), Required = true, Description = "User login details")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(string), Description = "The JWT token for the authenticated user")]
    [OpenApiResponseWithBody(statusCode: HttpStatusCode.BadRequest, contentType: "application/json", bodyType: typeof(ProblemDetails), Description = "Invalid request")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "users/login")]
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        var request = await req.ReadFromJsonAsync<LoginRequest>(cancellationToken: cancellationToken)
            ?? throw new InvalidOperationException("Invalid request payload.");

        var command = new LoginUserCommand(Email: request.Email, Password: request.Password);

        Result<string> result = await handler.Handle(command, cancellationToken);

        if (result.IsFailure)
        {
            return CustomResults.Problem(result);
        }

        return new OkObjectResult(result.Value);
    }
}
