using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;

public class NothingFoundReturningCommandNodeLink : INextCommandParserLink
{
    public INextCommandParserLink AddNext(INextCommandParserLink nextLink)
    {
        throw new InvalidOperationException("Cannot add node to terminal command link");
    }

    public NextCommandParseResult Execute(IEnumerator<Token> tokenEnumerator)
    {
        return new NextCommandParseResult.NothingFound();
    }
}