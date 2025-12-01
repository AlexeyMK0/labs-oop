using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class TreeGotoCommand : ICommand
{
    private readonly FileSystemCore _fileSystemCore;

    private readonly string _whereToGo;

    public TreeGotoCommand(FileSystemCore fileSystemCore, string whereToGo)
    {
        _fileSystemCore = fileSystemCore;
        _whereToGo = whereToGo;
    }

    public CommandResult Execute()
    {
        FindDirectoryResult directoryFindResult = _fileSystemCore.State.FindDirectory(_whereToGo, _fileSystemCore);
        if (directoryFindResult is not FindDirectoryResult.Success successFindResult)
            return new CommandResult.Failure(new DirectoryNotFoundFailure(_whereToGo));

        if (_fileSystemCore.State.ChangeDirectory(successFindResult.Directory, _fileSystemCore) is false)
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}