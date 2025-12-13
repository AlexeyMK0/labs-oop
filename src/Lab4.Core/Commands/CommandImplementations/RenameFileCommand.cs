using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Rename;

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
        FindFileManagerResult findFileManagerResult = fileSystemCore.State.GetManager(fileSystemCore);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        IFileSystemManager manager = foundManager.FileSystemManager;

        IFile? foundFile = manager.FindFile(_fileToRename);
        if (foundFile is null)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToRename));

        // TODO: Maybe add validation chain
        if (!manager.IsPureFileName(_newName))
            return new CommandResult.Failure(new NameIsNotPureFailure(_newName));

        IDirectory parentDirectory = manager.FindParent(foundFile) ??
            throw new InvalidOperationException($"Couldn't find parent of {foundFile.AbsolutePath}");

        if (manager.ContainsEntity(parentDirectory, _newName))
            return new CommandResult.Failure(new FileAlreadyExistsFailure(parentDirectory, _newName));

        manager.RenameFile(foundFile, _newName);
        return new CommandResult.Success();
    }
}