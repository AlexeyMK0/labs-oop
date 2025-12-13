using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class DeleteFileCommand : ICommand
{
    private readonly string _fileToDelete;

    public DeleteFileCommand(string fileToDelete)
    {
        _fileToDelete = fileToDelete;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        string fullPathToFile = fileSystem.AssurePathIsFull(_fileToDelete, applicationContext.WorkingDirectory);
        if (!fileSystem.FileExists(fullPathToFile))
            return new CommandResult.Failure(new FileNotFoundFailure(fullPathToFile));

        fileSystem.DeleteFile(fullPathToFile);
        return new CommandResult.Success();
    }
}