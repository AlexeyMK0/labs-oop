using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class CopyFileCommand : ICommand
{
    private readonly string _fileToCopy;

    private readonly string _whereToPut;

    public CopyFileCommand(string fileToCopy, string whereToPut)
    {
        _fileToCopy = fileToCopy;
        _whereToPut = whereToPut;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        string fullPathToFile = fileSystem.AssurePathIsFull(_fileToCopy, applicationContext.WorkingDirectory);
        if (!fileSystem.FileExists(fullPathToFile))
            return new CommandResult.Failure(new FileNotFoundFailure(fullPathToFile));

        string fullPathToDirectory = fileSystem.AssurePathIsFull(_whereToPut, applicationContext.WorkingDirectory);
        if (!fileSystem.DirectoryExists(fullPathToDirectory))
            return new CommandResult.Failure(new DirectoryNotFoundFailure(fullPathToDirectory));

        string newPath = fileSystem.AssurePathIsFull(fileSystem.GetFileName(fullPathToFile), fullPathToDirectory);
        if (fileSystem.FileExists(newPath))
            return new CommandResult.Failure(new FileAlreadyExistsFailure(newPath));

        fileSystem.CopyFile(fullPathToFile, newPath);
        return new CommandResult.Success();
    }
}