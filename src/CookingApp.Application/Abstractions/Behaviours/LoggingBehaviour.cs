using CookingApp.Application.Common;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace CookingApp.Application.Abstractions.Behaviours;

public sealed class CommandLogginBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<CommandLogginBehavior<TRequest, TResponse>> _logger;

    public CommandLogginBehavior(ILogger<CommandLogginBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Handling command {CommandName}.", name);

        var response = await next();
        stopwatch.Stop();

        if (response is Result result)
        {
            if (result.IsSuccess)
            {
                _logger.LogInformation("Command {CommandName} handled successfully in {ElapsedMilliseconds}ms.", name, stopwatch.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogWarning("Command {CommandName} failed in {ElapsedMilliseconds}ms. Error: {Error}.", name, stopwatch.ElapsedMilliseconds, result.Error);
            }
        }
        return response;
    }
}

public sealed class QueryLoggingBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<QueryLoggingBehavior<TRequest, TResponse>> _logger;
    public QueryLoggingBehavior(ILogger<QueryLoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var name = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Handling query {QueryName}.", name);

        var response = await next();
        stopwatch.Stop();

        if (response is Result result)
        {
            if (result.IsSuccess)
            {
                _logger.LogInformation("Query {QueryName} handled successfully in {ElapsedMilliseconds}ms.", name, stopwatch.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogWarning("Query {QueryName} failed in {ElapsedMilliseconds}ms. Error: {Error}.", name, stopwatch.ElapsedMilliseconds, result.Error);
            }
        }
        return response;
    }
}