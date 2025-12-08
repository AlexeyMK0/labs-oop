using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

public class FileCommandParserNode : ICommandParserNode
{
    private readonly INextCommandParserLink _children;

    public FileCommandParserNode(INextCommandParserLink children)
    {
        _children = children;
    }

    public bool CanEat(Token token)
    {
        return token.Value == "file";
    }

    public ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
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