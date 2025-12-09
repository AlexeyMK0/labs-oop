using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;

public abstract record CommandBuilderProcessingResult
{
    public sealed record Success(bool HasNextToken) : CommandBuilderProcessingResult;

    public record LackOfArguments() : CommandBuilderProcessingResult;

    public sealed record LackOfArguments<T>(IPositionalArgumentParserLink<T> NextLink) : LackOfArguments
        where T : ICommandBuilder;

    public sealed record Failure(string Reason) : CommandBuilderProcessingResult;
}