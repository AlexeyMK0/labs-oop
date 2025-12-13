using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

public class FileAlreadyExistsFailure : ICommandFailureReason
{
    public IDirectory Directory { get; }

    public string FileName { get; }

    public FileAlreadyExistsFailure(IDirectory directory, string fileName)
    {
        Directory = directory;
        FileName = fileName;
    }

    public override string ToString()
    {
        return $"File with name {FileName} in directory {Directory.AbsolutePath} already exists.";
    }
}