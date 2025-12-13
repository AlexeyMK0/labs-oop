namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Connect;

public class AlreadyConnectedFailure : ICommandFailureReason
{
    public string ConnectedTo { get; }

    public AlreadyConnectedFailure(string connectedTo)
    {
        ConnectedTo = connectedTo;
    }

    public override string ToString()
    {
        return "Already connected to " + ConnectedTo;
    }
}