namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

public class FlagArgumentProcessingFailure : IParseCommandResultFailureReason
{
    private readonly string _reason;

    public FlagArgumentProcessingFailure(string reason)
    {
        _reason = reason;
    }

    public override string ToString()
    {
        return "Flag argument processing failure: " + _reason;
    }
}