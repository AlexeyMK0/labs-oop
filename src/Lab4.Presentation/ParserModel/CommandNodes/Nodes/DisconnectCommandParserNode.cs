using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

public class DisconnectCommandParserNode : ICommandParserNode
{
    private readonly string _name;

    public DisconnectCommandParserNode(string name)
    {
        _name = name;
    }

    public bool CanEat(Token token)
    {
        return token.Value == _name;
    }

    public ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        tokens.MoveNext();
        return new ParseCommandResult.Success(new DisconnectCommand());
    }
}