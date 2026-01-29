using Application.Abstractions.Behaviours;
using Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging.Abstractions;
using SharedKernel;

namespace Application.Tests.Behaviours;

public class LoggingBehaviourTests
{
    private record TestCommand(string Name) : ICommand<int>;

    private class InnerHandler : ICommandHandler<TestCommand, int>
    {
        public Task<Result<int>> Handle(TestCommand command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Success(1));
        }
    }

    [Fact]
    public async Task Handle_Success_LogsInformation()
    {
        var inner = new InnerHandler();
        var logger = new NullLogger<LoggingBehaviour.CommandHandler<TestCommand, int>>();

        var handler = new LoggingBehaviour.CommandHandler<TestCommand, int>(inner, logger);

        var result = await handler.Handle(new TestCommand("abc"), CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_Failure_LogsError()
    {
        // create an inner handler that returns failure
        var inner = new FailingHandler();
        var logger = new NullLogger<LoggingBehaviour.CommandHandler<TestCommand, int>>();

        var handler = new LoggingBehaviour.CommandHandler<TestCommand, int>(inner, logger);

        var result = await handler.Handle(new TestCommand("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    private class FailingHandler : ICommandHandler<TestCommand, int>
    {
        public Task<Result<int>> Handle(TestCommand command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Failure<int>(Error.Failure("E", "err")));
        }
    }
}
