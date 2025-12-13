namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.TreeList;

public class WorkingDirectoryNotFoundFailure : ICommandFailureReason
{
    public override string ToString()
    {
        return "Working Directory not found";
    }
}