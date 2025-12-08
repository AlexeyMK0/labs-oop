namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public abstract record FlagProcessingResult
{
    public sealed record Success(bool HasNextToken) : FlagProcessingResult;

    public sealed record Failure(string Reason) : FlagProcessingResult;

    public sealed record NothingFound(bool HasNextToken) : FlagProcessingResult;
}