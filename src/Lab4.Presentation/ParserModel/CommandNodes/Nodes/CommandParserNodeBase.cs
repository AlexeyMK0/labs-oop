using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

public abstract class CommandParserNodeBase : ICommandParserNode
{
    private readonly string _name;

    protected CommandParserNodeBase(string name)
    {
        _name = name;
    }

    public bool CanEat(Token token)
    {
        return token.Value == _name;
    }

    public abstract ParseCommandResult Eat(IEnumerator<Token> tokens);

    /*public ParseCommandResult Eat(IEnumerator<Token> tokens)
    {
        tokens.MoveNext();

        ParseCommandResult? nextCommandParseResult = TryParseNextCommand(tokens);
        if (nextCommandParseResult is not null)
            return nextCommandParseResult;

        TBuilder? builder = CreateBuilder();
        if (builder is null)
            throw new NotImplementedException("Link " + _name + " is terminal, but has no command builder");

        CommandBuilderProcessingResult positionalsParsingResult = ExecutePositionalsParsing(tokens, builder);
        bool hasNext = false;
        switch (positionalsParsingResult)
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
            FlagsProcessingResult flagsResult = ParseNextFlag(tokens, builder);
            switch (flagsResult)
            {
                case CommandBuilderProcessingResult.Failure flagFailure:
                    return new ParseCommandResult.Failure(new FlagArgumentProcessingFailure(flagFailure.Reason));
                case CommandBuilderProcessingResult.Success flagSuccess:
                    hasNext = flagSuccess.HasNextToken;
                    break;
                case CommandBuilderProcessingResult.NothingFound:
                    flagFound = false;
                    break;
            }
        }

        BuildResult buildResult = commandBuilder.Build();
        return buildResult switch
        {
            BuildResult.Success success => new ParseCommandResult.Success(success.Command),
            BuildResult.Failure failure => new ParseCommandResult.Failure(
                new MissingCommandArgumentsFailure(failure.MissingArguments)),
            _ => throw new InvalidOperationException("Unknown build result"),
        };
    }

    protected abstract ParseCommandResult? TryParseNextCommand(IEnumerator<Token> tokens);

    protected abstract TBuilder? CreateBuilder();

    protected abstract CommandBuilderProcessingResult ExecutePositionalsParsing(
        IEnumerator<Token> tokens,
        TBuilder builder);

    protected abstract FlagsProcessingResult ParseNextFlag(IEnumerator<Token> tokens, TBuilder builder);*/
}