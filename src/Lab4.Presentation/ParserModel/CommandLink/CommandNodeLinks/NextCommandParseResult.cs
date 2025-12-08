using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;

public abstract record NextCommandParseResult
{
    public sealed record NodeFound(ParseCommandResult ParseCommandResult) : NextCommandParseResult;

    public sealed record NothingFound() : NextCommandParseResult;
}