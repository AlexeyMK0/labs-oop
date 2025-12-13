using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

public class FileShowCommandParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter CommandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<FileShowCommandBuilder> _positionalArgsChain;

    private readonly IFlagParserLink<FileShowCommandBuilder> _flagsChain;

    private readonly string _name;

    public FileShowCommandParserNode(
        string name,
        IPositionalArgumentParserLink<FileShowCommandBuilder> positionalArgsChain,
        IFlagParserLink<FileShowCommandBuilder> flagsChain)
    {
        _positionalArgsChain = positionalArgsChain;
        _flagsChain = flagsChain;
        _name = name;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        if (tokens.Current.Value != _name)
        {
            return CallNext(tokens);
        }

        var commandBuilder = new FileShowCommandBuilder();

        if (!tokens.MoveNext())
        {
            return CommandParseResultConverter.Process(commandBuilder.Build());
        }

        PositionalArgumentsProcessingResult result = _positionalArgsChain.Execute(commandBuilder, tokens);
        bool hasNext = false;
        switch (result)
        {
            case PositionalArgumentsProcessingResult.Success positionalSuccess:
                hasNext = positionalSuccess.HasNextToken;
                break;
            case PositionalArgumentsProcessingResult.Failure positionalFailure:
                return new ParseCommandResult.Failure(
                    new PositionalArgumentProcessingFailure(positionalFailure.Reason));
            case PositionalArgumentsProcessingResult.LackOfArguments:
                return CommandParseResultConverter.Process(commandBuilder.Build());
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

        return CommandParseResultConverter.Process(commandBuilder.Build());
    }
}