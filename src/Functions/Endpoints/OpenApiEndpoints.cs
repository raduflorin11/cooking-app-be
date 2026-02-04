using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Diagnostics.CodeAnalysis;

namespace Functions.Endpoints;

/// <summary>
/// Provides alternative API documentation UIs.
/// The OpenAPI extension automatically provides:
/// - Swagger UI: /api/swagger/ui
/// - OpenAPI JSON: /api/openapi/{version}.json
/// - OAuth2 Redirect: /api/oauth2-redirect.html
/// </summary>

[ExcludeFromCodeCoverage]
public sealed class OpenApiEndpoints
{
    [Function("GetScalarUI")]
    [OpenApiOperation(operationId: "GetScalarUI", tags: ["Documentation"], Summary = "Scalar API Reference UI", Description = "Alternative modern API documentation UI")]
    [OpenApiResponseWithoutBody(statusCode: System.Net.HttpStatusCode.OK, Description = "Returns the Scalar UI HTML page")]
    public IActionResult GetScalarUI(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "scalar")]
        HttpRequest req)
    {
        var baseUrl = $"{req.Scheme}://{req.Host}";

        var html = $$"""
            <!DOCTYPE html>
            <html>
            <head>
                <title>Cooking App API - Scalar</title>
                <meta charset="utf-8" />
                <meta name="viewport" content="width=device-width, initial-scale=1" />
            </head>
            <body>
                <script id="api-reference" data-url="{{baseUrl}}/api/openapi/v3.json"></script>
                <script src="https://cdn.jsdelivr.net/npm/@scalar/api-reference"></script>
            </body>
            </html>
            """;

        return new ContentResult
        {
            Content = html,
            ContentType = "text/html",
            StatusCode = StatusCodes.Status200OK
        };
    }
}
