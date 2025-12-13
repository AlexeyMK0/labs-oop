namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;

public class FileAlreadyExistsFailure : ICommandFailureReason
{
    public string FileName { get; }

    public FileAlreadyExistsFailure(string fileName)
    {
        FileName = fileName;
    }

    public override string ToString()
    {
        return $"File with name {FileName} already exists.";
    }
}