using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

public class FileCopyParserNode : CommandParserNodeBase
{
    private static readonly BuildResultToParseCommandParseResultConverter CommandParseResultConverter = new();

    private readonly IPositionalArgumentParserLink<FileCopyCommandBuilder> _positionalArgsChain;

    private readonly string _name;

    public FileCopyParserNode(
        string name,
        IPositionalArgumentParserLink<FileCopyCommandBuilder> positionalArgsChain)
    {
        _name = name;
        _positionalArgsChain = positionalArgsChain;
    }

    public override ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        if (tokens.Current.Value != _name)
        {
            return CallNext(tokens);
        }

        var commandBuilder = new FileCopyCommandBuilder();

        if (!tokens.MoveNext())
        {
            return CommandParseResultConverter.Process(commandBuilder.Build());
        }

        PositionalArgumentsProcessingResult positionalResult = _positionalArgsChain.Execute(commandBuilder, tokens);
        return positionalResult switch
        {
            PositionalArgumentsProcessingResult.Success
                or PositionalArgumentsProcessingResult.LackOfArguments =>
                CommandParseResultConverter.Process(commandBuilder.Build()),
            PositionalArgumentsProcessingResult.Failure positionalFailure =>
                new ParseCommandResult.Failure(
                    new PositionalArgumentProcessingFailure(positionalFailure.Reason)),
            _ => throw new InvalidOperationException("Unknown positional result type"),
        };
    }
}