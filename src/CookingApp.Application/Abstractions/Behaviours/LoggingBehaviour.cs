using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace CookingApp.Application.Abstractions.Behaviours;

internal sealed class CommandLogginBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<CommandLogginBehavior<TRequest, TResponse>> _logger;

    public CommandLogginBehavior(ILogger<CommandLogginBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}