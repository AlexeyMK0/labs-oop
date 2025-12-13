using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;

public class Parser
{
    private readonly ITokenizer _tokenizer;

    private readonly ICommandParserNode _availableCommands;

    public Parser(ITokenizer tokenizer, ICommandParserNode availableCommands)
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

        ParseCommandResult result = _availableCommands.Eat(tokens);
        if (result is ParseCommandResult.CommandNotFound)
            return new ParseCommandResult.Failure(new InvalidCommand(tokens.Current));

        return result;
    }
}