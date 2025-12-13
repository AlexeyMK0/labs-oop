using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

public class FileCommandParserNode : CommandParserNodeBase
{
    private readonly ICommandParserNode _children;

    private readonly string _name;

    public FileCommandParserNode(ICommandParserNode children, string name)
    {
        _children = children;
        _name = name;
    }

    public bool CanEat(Token token)
    {
        return token.Value == _name;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        if (tokens.Current.Value != _name)
        {
            return CallNext(tokens);
        }

        if (!tokens.MoveNext())
            return new ParseCommandResult.Failure(new UnexpectedCommandEnd());

        return _children.Eat(tokens);
    }
}