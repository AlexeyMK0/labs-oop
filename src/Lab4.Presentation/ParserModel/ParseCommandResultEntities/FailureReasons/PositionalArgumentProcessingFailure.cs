namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

public class PositionalArgumentProcessingFailure : IParseCommandResultFailureReason
{
    private readonly string _reason;

    public PositionalArgumentProcessingFailure(string reason)
    {
        _reason = reason;
    }

    public override string ToString()
    {
        return "Positional argument processing failure: " + _reason;
    }
}