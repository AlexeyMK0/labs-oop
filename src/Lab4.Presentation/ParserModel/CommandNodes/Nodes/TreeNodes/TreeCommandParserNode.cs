using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

public class TreeCommandParserNode : ICommandParserNode
{
    private readonly INextCommandParserLink _children;

    private readonly string _name;

    public TreeCommandParserNode(INextCommandParserLink children, string name)
    {
        _children = children;
        _name = name;
    }

    public bool CanEat(Token token)
    {
        return token.Value == _name;
    }

    public ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        Console.WriteLine("Now in FileCommandParserNode");
        if (!tokens.MoveNext())
            return new ParseCommandResult.Failure(new UnexpectedCommandEnd());

        NextCommandParseResult result = _children.Execute(tokens);
        return result switch
        {
            NextCommandParseResult.NodeFound foundNode => foundNode.ParseCommandResult,
            NextCommandParseResult.NothingFound => new ParseCommandResult.Failure(new InvalidCommand(tokens.Current)),
            _ => throw new InvalidOperationException("unknown node type"),
        };
    }
}