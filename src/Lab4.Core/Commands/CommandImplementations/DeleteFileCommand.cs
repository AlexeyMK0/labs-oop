using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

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
        FindFileManagerResult findFileManagerResult = applicationContext.State.GetManager(applicationContext);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        IFileSystemManager manager = foundManager.FileSystemManager;

        IFile? foundFile = manager.FindFile(_fileToDelete);
        if (foundFile is null)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToDelete));

        manager.DeleteFile(foundFile);
        return new CommandResult.Success();
    }
}