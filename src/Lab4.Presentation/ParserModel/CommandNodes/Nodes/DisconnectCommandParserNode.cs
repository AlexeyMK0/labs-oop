using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

public class DisconnectCommandParserNode : CommandParserNodeBase
{
    private readonly string _name;

    public DisconnectCommandParserNode(string name)
    {
        _name = name;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        if (tokens.Current.Value != _name)
        {
            return CallNext(tokens);
        }

        tokens.MoveNext();
        return new ParseCommandResult.Success(new DisconnectCommand());
    }
}