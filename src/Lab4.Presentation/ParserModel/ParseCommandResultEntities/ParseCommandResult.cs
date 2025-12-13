using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;

public abstract record ParseCommandResult
{
    public sealed record Success(ICommand Command) : ParseCommandResult;

    public sealed record Failure(IParseCommandResultFailureReason Reason) : ParseCommandResult;

    public sealed record CommandNotFound() : ParseCommandResult;
}