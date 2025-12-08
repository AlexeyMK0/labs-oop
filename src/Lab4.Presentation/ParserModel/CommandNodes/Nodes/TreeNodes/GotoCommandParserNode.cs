using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

public class GotoCommandParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter _commandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<TreeGotoCommandBuilder> _positionalArgsChain;

    public GotoCommandParserNode(
        string name,
        IPositionalArgumentParserLink<TreeGotoCommandBuilder> positionalArgsChain) : base(name)
    {
        _positionalArgsChain = positionalArgsChain;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        var commandBuilder = new TreeGotoCommandBuilder();

        if (!tokens.MoveNext())
            return _commandParseResultConverter.Process(commandBuilder.Build());

        CommandBuilderProcessingResult positionalResult = _positionalArgsChain.Execute(commandBuilder, tokens);
        if (positionalResult is CommandBuilderProcessingResult.Failure failure)
            return new ParseCommandResult.Failure(new PositionalArgumentProcessingFailure(failure.Reason));

        return _commandParseResultConverter.Process(commandBuilder.Build());
    }
}