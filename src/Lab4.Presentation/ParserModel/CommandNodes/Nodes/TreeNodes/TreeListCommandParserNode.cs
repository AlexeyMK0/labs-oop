using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

public class TreeListCommandParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter _commandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<TreeListCommandBuilder> _positionalArgsChain;

    private readonly IFlagParserLink<TreeListCommandBuilder> _flagsChain;

    public TreeListCommandParserNode(
        string name,
        IPositionalArgumentParserLink<TreeListCommandBuilder> positionalArgsChain,
        IFlagParserLink<TreeListCommandBuilder> flagsChain) : base(name)
    {
        _positionalArgsChain = positionalArgsChain;
        _flagsChain = flagsChain;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        var commandBuilder = new TreeListCommandBuilder();

        if (!tokens.MoveNext())
        {
            return _commandParseResultConverter.Process(commandBuilder.Build());
        }

        commandBuilder.WithTextWriter(Console.Out);

        CommandBuilderProcessingResult result = _positionalArgsChain.Execute(commandBuilder, tokens);
        bool hasNext = false;
        switch (result)
        {
            case CommandBuilderProcessingResult.Success positionalSuccess:
                hasNext = positionalSuccess.HasNextToken;
                break;
            case CommandBuilderProcessingResult.Failure positionalFailure:
                return new ParseCommandResult.Failure(
                    new PositionalArgumentProcessingFailure(positionalFailure.Reason));
            default:
                throw new InvalidOperationException("Unexpected CommandBuilderProcessingResult");
        }

        bool flagFound = true;
        while (hasNext && flagFound)
        {
            FlagProcessingResult flagsResult = _flagsChain.Execute(commandBuilder, tokens);
            switch (flagsResult)
            {
                case FlagProcessingResult.Failure flagFailure:
                    return new ParseCommandResult.Failure(new FlagArgumentProcessingFailure(flagFailure.Reason));
                case FlagProcessingResult.Success flagSuccess:
                    hasNext = flagSuccess.HasNextToken;
                    break;
                case FlagProcessingResult.NothingFound:
                    flagFound = false;
                    break;
            }
        }

        BuildResult buildResult = commandBuilder.Build();
        return _commandParseResultConverter.Process(commandBuilder.Build());
    }
}