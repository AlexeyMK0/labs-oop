namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Connect;

public class FailDuringConnection : ICommandFailureReason
{
    private readonly string _reason;

    public FailDuringConnection(string reason)
    {
        _reason = reason;
    }

    public override string ToString()
    {
        return "Fail during connection: " + _reason;
    }
}