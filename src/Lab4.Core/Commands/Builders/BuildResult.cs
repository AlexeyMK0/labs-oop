namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders;

public abstract record BuildResult
{
    public sealed record Success(ICommand Command) : BuildResult;

    public sealed record Failure(IEnumerable<string> MissingArguments) : BuildResult;
}