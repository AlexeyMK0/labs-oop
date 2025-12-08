using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;

public class Parser
{
    private readonly ITokenizer _tokenizer;

    private readonly INextCommandParserLink _availableCommands;

    public Parser(ITokenizer tokenizer, INextCommandParserLink availableCommands)
    {
        _tokenizer = tokenizer;
        _availableCommands = availableCommands;
    }

    public ParseCommandResult ParseCommand(string line)
    {
        IEnumerator<Token> tokens = _tokenizer.Tokenize(line).GetEnumerator();

        if (!tokens.MoveNext())
        {
            return new ParseCommandResult.Failure(new UnexpectedCommandEnd());
        }

        ParseCommandResult commandResult = new ParseCommandResult.Failure(new InvalidCommand(tokens.Current));

        NextCommandParseResult result = _availableCommands.Execute(tokens);
        if (result is NextCommandParseResult.NodeFound nodeFound)
            return nodeFound.ParseCommandResult;

        return commandResult;
    }
}