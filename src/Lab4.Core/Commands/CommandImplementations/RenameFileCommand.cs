using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class RenameFileCommand : ICommand
{
    private readonly string _fileToRename;

    private readonly string _newName;

    public RenameFileCommand(string fileToRename, string newName)
    {
        _fileToRename = fileToRename;
        _newName = newName;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        string fullPathToFile = fileSystem.AssurePathIsFull(_fileToRename, applicationContext.WorkingDirectory);
        if (!fileSystem.FileExists(fullPathToFile))
            return new CommandResult.Failure(new FileNotFoundFailure(fullPathToFile));

        string parentDirectoryName = fileSystem.GetParentName(fullPathToFile) ??
                                     throw new InvalidOperationException("Parent name of full path is null");
        string newFileName = fileSystem.AssurePathIsFull(_newName, parentDirectoryName);
        if (fileSystem.FileExists(newFileName))
            return new CommandResult.Failure(new FileAlreadyExistsFailure(newFileName));

        fileSystem.RenameFile(fullPathToFile, newFileName);
        return new CommandResult.Success();
    }
}