using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class RenameFileCommand : ICommand
{
    private readonly string _fileToRename;

    private readonly string _newName;

    public RenameFileCommand(string fileToRename, string newName)
    {
        _fileToRename = fileToRename;
        _newName = newName;
    }

    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        // TODO: check for file colision
        FindFileManagerResult findFileManagerResult = fileSystemCore.State.GetManager(fileSystemCore);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        IFileSystemManager manager = foundManager.FileSystemManager;

        IFile? foundFile = manager.FindFile(_fileToRename);
        if (foundFile is null)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToRename));

        // TODO: check if _newName is not path
        manager.RenameFile(foundFile, _newName);
        return new CommandResult.Success();
    }
}