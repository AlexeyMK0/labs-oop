using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

public class InvalidCommand : IParseCommandResultFailureReason
{
    private readonly Token _badToken;

    public InvalidCommand(Token badToken)
    {
        _badToken = badToken;
    }

    public override string ToString()
    {
        return $"Invalid command {_badToken.Value}";
    }
}