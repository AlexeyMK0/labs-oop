namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Disconnect;

public class AlreadyDisconnected : ICommandFailureReason
{
    public override string ToString()
    {
        return "Already disconnected";
    }
}