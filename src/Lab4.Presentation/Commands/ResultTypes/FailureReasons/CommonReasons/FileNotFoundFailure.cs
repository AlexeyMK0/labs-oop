namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

public class FileNotFoundFailure : ICommandFailureReason
{
    private readonly string _filePath;

    public FileNotFoundFailure(string filePath)
    {
        _filePath = filePath;
    }

    public override string ToString()
    {
        return $"File {_filePath} not found or unavailable";
    }
}