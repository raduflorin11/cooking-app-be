using Application.Abstractions.Behaviours;
using Application.Abstractions.Messaging;
using FluentValidation;
using FluentValidation.Results;
using Moq;
using SharedKernel;

namespace Application.Tests.Behaviours;

public class ValidationBehaviourTests
{
    public record TestCommand(string Name) : ICommand<int>;
    public record TestCommandBase(string Name) : ICommand;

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

    [Fact]
    public async Task Handle_WithNoValidationErrors_ReturnsInnerResult()
    {
        var inner = new InnerHandler();
        var validators = Array.Empty<IValidator<TestCommand>>();

        var handler = new ValidationBehaviour.CommandHandler<TestCommand, int>(inner, validators);

        var result = await handler.Handle(new TestCommand("abc"), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value);
    }

    [Fact]
    public async Task Handle_WithValidationErrors_ReturnsFailure()
    {
        var inner = new InnerHandler();
        var validatorMock = new Mock<IValidator<TestCommand>>();
        validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<TestCommand>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("Name", "error") }));

        var validators = new IValidator<TestCommand>[] { validatorMock.Object };

        var handler = new ValidationBehaviour.CommandHandler<TestCommand, int>(inner, validators);

        var result = await handler.Handle(new TestCommand("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }

    [Fact]
    public async Task Handle_CommandBase_WithNoValidationErrors_ReturnsInnerResult()
    {
        var inner = new InnerBaseHandler();
        var validators = Array.Empty<IValidator<TestCommandBase>>();

        var handler = new ValidationBehaviour.CommandBaseHandler<TestCommandBase>(inner, validators);

        var result = await handler.Handle(new TestCommandBase("abc"), CancellationToken.None);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_CommandBase_WithValidationErrors_ReturnsFailure()
    {
        var inner = new InnerBaseHandler();
        var validatorMock = new Mock<IValidator<TestCommandBase>>();
        validatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<TestCommandBase>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(new[] { new ValidationFailure("Name", "error") }));

        var validators = new IValidator<TestCommandBase>[] { validatorMock.Object };

        var handler = new ValidationBehaviour.CommandBaseHandler<TestCommandBase>(inner, validators);

        var result = await handler.Handle(new TestCommandBase("abc"), CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorType.Validation, result.Error.Type);
    }
}
