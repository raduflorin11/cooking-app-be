using Application.Abstractions.Behaviours;
using Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging.Abstractions;
using SharedKernel;

namespace Application.Tests.Behaviours;

public class LoggingBehaviourTests
{
    private record TestCommand(string Name) : ICommand<int>;
    private record TestCommandBase(string Name) : ICommand;
    private record TestQuery(string Name) : IQuery<int>;

    private class InnerHandler : ICommandHandler<TestCommand, int>
    {
        public Task<Result<int>> Handle(TestCommand command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Success(1));
        }
    }

    private class InnerBaseHandler : ICommandHandler<TestCommandBase>
    {
        public Task<Result> Handle(TestCommandBase command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Success());
        }
    }

    private class QueryHandler : IQueryHandler<TestQuery, int>
    {
        public Task<Result<int>> Handle(TestQuery query, CancellationToken cancellationToken)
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
        var inner = new FailingHandler();
        var logger = new NullLogger<LoggingBehaviour.CommandHandler<TestCommand, int>>();

        var handler = new LoggingBehaviour.CommandHandler<TestCommand, int>(inner, logger);

        var result = await handler.Handle(new TestCommand("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_CommandBase_Success_LogsInformation()
    {
        var inner = new InnerBaseHandler();
        var logger = new NullLogger<LoggingBehaviour.CommandBaseHandler<TestCommandBase>>();

        var handler = new LoggingBehaviour.CommandBaseHandler<TestCommandBase>(inner, logger);

        var result = await handler.Handle(new TestCommandBase("abc"), CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_CommandBase_Failure_LogsError()
    {
        var inner = new FailingBaseHandler();
        var logger = new NullLogger<LoggingBehaviour.CommandBaseHandler<TestCommandBase>>();

        var handler = new LoggingBehaviour.CommandBaseHandler<TestCommandBase>(inner, logger);

        var result = await handler.Handle(new TestCommandBase("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Handle_Query_Success_LogsInformation()
    {
        var inner = new QueryHandler();
        var logger = new NullLogger<LoggingBehaviour.QueryHandler<TestQuery, int>>();

        var handler = new LoggingBehaviour.QueryHandler<TestQuery, int>(inner, logger);

        var result = await handler.Handle(new TestQuery("abc"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value);
    }

    [Fact]
    public async Task Handle_Query_Failure_LogsError()
    {
        var inner = new FailingQueryHandler();
        var logger = new NullLogger<LoggingBehaviour.QueryHandler<TestQuery, int>>();

        var handler = new LoggingBehaviour.QueryHandler<TestQuery, int>(inner, logger);

        var result = await handler.Handle(new TestQuery("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
    }

    private class FailingHandler : ICommandHandler<TestCommand, int>
    {
        public Task<Result<int>> Handle(TestCommand command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Failure<int>(Error.Failure("E", "err")));
        }
    }

    private class FailingBaseHandler : ICommandHandler<TestCommandBase>
    {
        public Task<Result> Handle(TestCommandBase command, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Failure(Error.Failure("E", "err")));
        }
    }

    private class FailingQueryHandler : IQueryHandler<TestQuery, int>
    {
        public Task<Result<int>> Handle(TestQuery query, CancellationToken cancellationToken)
        {
            return Task.FromResult(Result.Failure<int>(Error.Failure("E", "err")));
        }
    }
}
