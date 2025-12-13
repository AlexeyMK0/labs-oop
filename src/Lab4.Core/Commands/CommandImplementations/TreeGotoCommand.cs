using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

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
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        string fullPathToDirectory = fileSystem.AssurePathIsFull(_whereToGo, applicationContext.WorkingDirectory);
        if (!fileSystem.EntityExistsInDirectory(fullPathToDirectory, applicationContext.ConnectionDirectory)
            || !fileSystem.DirectoryExists(fullPathToDirectory))
        {
            return new CommandResult.Failure(new DirectoryNotFoundFailure(fullPathToDirectory));
        }

        applicationContext.ChangeDirectory(fullPathToDirectory);
        return new CommandResult.Success();
    }
}