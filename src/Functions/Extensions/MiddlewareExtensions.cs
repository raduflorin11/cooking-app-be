using Functions.Middleware;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Hosting;

namespace Functions.Extensions;

public static class MiddlewareExtensions
{
    public static IFunctionsWorkerApplicationBuilder UseJwtAuthentication(this IFunctionsWorkerApplicationBuilder builder)
    {
        builder.UseMiddleware<JwtAuthenticationMiddleware>();
        return builder;
    }

    public static IFunctionsWorkerApplicationBuilder UseRequestContextLogging(this IFunctionsWorkerApplicationBuilder builder)
    {
        builder.UseMiddleware<RequestContextLoggingMiddleware>();
        return builder;
    }

    public static IFunctionsWorkerApplicationBuilder UseExceptionHandler(this IFunctionsWorkerApplicationBuilder builder)
    {
        builder.UseMiddleware<ExceptionHandlingMiddleware>();
        return builder;
    }
}
