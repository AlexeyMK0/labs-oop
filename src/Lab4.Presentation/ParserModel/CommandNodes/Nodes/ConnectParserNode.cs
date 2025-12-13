using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

public class ConnectParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter CommandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<ConnectCommandBuilder> _positionalArgsChain;

    private readonly IFlagParserLink<ConnectCommandBuilder> _flagsChain;

    private readonly ICommandBuilderFactory<ConnectCommandBuilder> _builderFactory;

    private readonly string _name;

    public ConnectParserNode(
        string name,
        IPositionalArgumentParserLink<ConnectCommandBuilder> positionalArgsChain,
        IFlagParserLink<ConnectCommandBuilder> flagsChain,
        ICommandBuilderFactory<ConnectCommandBuilder> builderFactory)
    {
        _name = name;
        _positionalArgsChain = positionalArgsChain;
        _flagsChain = flagsChain;
        _builderFactory = builderFactory;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        if (tokens.Current.Value != _name)
        {
            return CallNext(tokens);
        }

        ConnectCommandBuilder commandBuilder = _builderFactory.Create();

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
                default:
                    throw new InvalidOperationException("Unexpected FlagProcessingResult");
            }
        }

        return CommandParseResultConverter.Process(commandBuilder.Build());
    }
}