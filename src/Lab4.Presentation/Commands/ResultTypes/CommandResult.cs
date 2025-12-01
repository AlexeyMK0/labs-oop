using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;

public abstract record CommandResult
{
    public sealed record Success : CommandResult { }

    public sealed record Failure(ICommandFailureReason Reason) : CommandResult;
}