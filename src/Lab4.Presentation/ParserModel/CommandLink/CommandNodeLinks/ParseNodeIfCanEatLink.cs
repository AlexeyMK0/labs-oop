using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;

public class ParseNodeIfCanEatLink : INextCommandParserLink
{
    private readonly ICommandParserNode _commandParserNode;

    private INextCommandParserLink? _next;

    public ParseNodeIfCanEatLink(ICommandParserNode commandParserNode)
    {
        _commandParserNode = commandParserNode;
    }

    public INextCommandParserLink AddNext(INextCommandParserLink nextLink)
    {
        if (_next is null)
        {
            _next = nextLink;
            return this;
        }

        _next.AddNext(nextLink);
        return this;
    }

    public NextCommandParseResult Execute(IEnumerator<Token> tokenEnumerator)
    {
        return _commandParserNode.CanEat(tokenEnumerator.Current) ?
            new NextCommandParseResult.NodeFound(_commandParserNode.Eat(tokenEnumerator)) :
            CallNext(tokenEnumerator);
    }

    private NextCommandParseResult CallNext(IEnumerator<Token> tokenEnumerator)
    {
        return _next is null ? new NextCommandParseResult.NothingFound() : _next.Execute(tokenEnumerator);
    }
}