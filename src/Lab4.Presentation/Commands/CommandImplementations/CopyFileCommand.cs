using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class CopyFileCommand : ICommand
{
    private readonly string _fileToCopy;

    private readonly string _whereToPut;

    public CopyFileCommand(string fileToCopy, string whereToPut)
    {
        _fileToCopy = fileToCopy;
        _whereToPut = whereToPut;
    }

    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        FindFileManagerResult findFileManagerResult = fileSystemCore.State.GetManager(fileSystemCore);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        IFileSystemManager manager = foundManager.FileSystemManager;

        IFile? foundFile = manager.FindFile(_fileToCopy);
        if (foundFile is null)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToCopy));

        IDirectory? foundDirectory = manager.FindDirectory(_whereToPut);
        if (foundDirectory is null)
            return new CommandResult.Failure(new DirectoryNotFoundFailure(_whereToPut));

        if (manager.ContainsEntity(foundDirectory, foundFile.Name))
            return new CommandResult.Failure(new FileAlreadyExistsFailure(foundDirectory, foundFile.Name));

        manager.CopyFile(foundFile, foundDirectory);
        return new CommandResult.Success();
    }
}