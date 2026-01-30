using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace Functions.Middleware;

public class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception occurred during function execution");

            var httpRequestData = await context.GetHttpRequestDataAsync();
            
            if (httpRequestData is not null)
            {
                var response = httpRequestData.CreateResponse(HttpStatusCode.InternalServerError);
                response.Headers.Add("Content-Type", "application/problem+json");

                var problemDetails = new
                {
                    type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
                    title = "Server failure",
                    status = (int)HttpStatusCode.InternalServerError
                };

                await response.WriteStringAsync(JsonSerializer.Serialize(problemDetails));

                context.GetInvocationResult().Value = response;
            }
        }
    }
}
