using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Serilog.Context;

namespace Functions.Middleware;

public class RequestContextLoggingMiddleware : IFunctionsWorkerMiddleware
{
    private const string CorrelationHeaderName = "Correlation-Id";

    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        var correlationId = GetCorrelationId(context);

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }

    private static string GetCorrelationId(FunctionContext context)
    {
        // Try to get correlation ID from HTTP request headers
        var httpRequestData = context.GetHttpRequestDataAsync().GetAwaiter().GetResult();

        if (httpRequestData?.Headers.TryGetValues(CorrelationHeaderName, out var values) == true)
        {
            var correlationId = values.FirstOrDefault();
            if (!string.IsNullOrEmpty(correlationId))
            {
                return correlationId;
            }
        }

        // Fall back to invocation ID
        return context.InvocationId.ToString();
    }
}
