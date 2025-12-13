using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

public abstract class CommandParserNodeBase : ICommandParserNode
{
    private ICommandParserNode? _next;

    public abstract ParseCommandResult Eat(IEnumerator<Token> tokens);

    public ICommandParserNode AddNext(ICommandParserNode link)
    {
        if (_next == null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return this;
    }

    protected ParseCommandResult CallNext(IEnumerator<Token> tokens)
    {
        if (_next is null)
        {
            return new ParseCommandResult.CommandNotFound();
        }

        return _next.Eat(tokens);
    }
}