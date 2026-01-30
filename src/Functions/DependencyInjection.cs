using Functions.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Functions;

public static class DependencyInjection
{
    /// <summary>
    /// Adds presentation layer services for Azure Functions.
    /// </summary>
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        // Global exception handling
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
