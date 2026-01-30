using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Configurations;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Enums;
using Microsoft.OpenApi.Models;

namespace Functions.Infrastructure;

public class OpenApiConfigurationOptions : DefaultOpenApiConfigurationOptions
{
    public override OpenApiInfo Info { get; set; } = new()
    {
        Version = "1.0.0",
        Title = "Cooking App API",
        Description = "API for the Cooking App backend",
        Contact = new OpenApiContact
        {
            Name = "Cooking App Team"
        }
    };

    public override OpenApiVersionType OpenApiVersion { get; set; } = OpenApiVersionType.V3;
}

public class OpenApiSecurityConfigurationOptions : DefaultOpenApiHttpTriggerAuthorization
{
    // This allows anonymous access while still enabling Bearer token auth for endpoints that need it
}
