namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

public class FileSystemDisconnectedFailure : ICommandFailureReason
{
    public override string ToString()
    {
        return "FileSystem disconnected";
    }
}