using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class TreeGotoCommand : ICommand
{
    private readonly string _whereToGo;

    public TreeGotoCommand(string whereToGo)
    {
        _whereToGo = whereToGo;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        FindFileManagerResult findFileManagerResult = applicationContext.State.GetManager(applicationContext);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        IFileSystemManager manager = foundManager.FileSystemManager;

        IDirectory? foundDirectory = manager.FindDirectory(_whereToGo);
        if (foundDirectory is null)
            return new CommandResult.Failure(new DirectoryNotFoundFailure(_whereToGo));

        manager.ChangeDirectory(foundDirectory);

        return new CommandResult.Success();
    }
}