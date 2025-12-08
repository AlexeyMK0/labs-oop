using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

public class FileRenameCommandParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter _commandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<FileRenameCommandBuilder> _positionalArgsChain;

    public FileRenameCommandParserNode(
        string name,
        IPositionalArgumentParserLink<FileRenameCommandBuilder> positionalArgsChain) : base(name)
    {
        _positionalArgsChain = positionalArgsChain;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        var commandBuilder = new FileRenameCommandBuilder();

        if (!tokens.MoveNext())
        {
            return _commandParseResultConverter.Process(commandBuilder.Build());
        }

        CommandBuilderProcessingResult positionalResult = _positionalArgsChain.Execute(commandBuilder, tokens);
        if (positionalResult is CommandBuilderProcessingResult.Failure failure)
        {
            return new ParseCommandResult.Failure(new PositionalArgumentProcessingFailure(failure.Reason));
        }

        return _commandParseResultConverter.Process(commandBuilder.Build());
    }
}