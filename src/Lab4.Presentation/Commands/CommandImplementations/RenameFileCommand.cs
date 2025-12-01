using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class RenameFileCommand : ICommand
{
    private readonly string _fileToRename;

    private readonly string _newName;

    private readonly FileSystemCore _fileSystemCore;

    public RenameFileCommand(string fileToRename, string newName, FileSystemCore core)
    {
        _fileToRename = fileToRename;
        _newName = newName;
        _fileSystemCore = core;
    }

    public CommandResult Execute()
    {
        // TODO: check for file colision
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(_fileToRename, _fileSystemCore);

        if (fileFindResult is not FindFileResult.Success foundFile)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToRename));

        if (_fileSystemCore.State.RenameFile(foundFile.File, _newName, _fileSystemCore) is false)
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}