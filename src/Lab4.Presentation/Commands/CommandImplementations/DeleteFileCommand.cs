using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class DeleteFileCommand : ICommand
{
    private readonly string _fileToDelete;

    private readonly FileSystemCore _fileSystemCore;

    public DeleteFileCommand(string fileToDelete, FileSystemCore fileSystemCore)
    {
        _fileToDelete = fileToDelete;
        _fileSystemCore = fileSystemCore;
    }

    public CommandResult Execute()
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(_fileToDelete, _fileSystemCore);

        if (fileFindResult is not FindFileResult.Success foundFile)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToDelete));

        if (_fileSystemCore.State.DeleteFile(foundFile.File, _fileSystemCore) is false)
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}