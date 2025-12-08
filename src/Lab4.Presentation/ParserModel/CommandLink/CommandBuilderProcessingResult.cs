namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;

public abstract record CommandBuilderProcessingResult
{
    public sealed record Success(bool HasNextToken) : CommandBuilderProcessingResult;

    public sealed record Failure(string Reason) : CommandBuilderProcessingResult;
}