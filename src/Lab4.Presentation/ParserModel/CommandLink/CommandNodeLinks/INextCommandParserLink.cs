using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;

public interface INextCommandParserLink
{
    INextCommandParserLink AddNext(INextCommandParserLink nextLink);

    NextCommandParseResult Execute(IEnumerator<Token> tokenEnumerator);
}