using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class CopyFileCommand : ICommand
{
    private readonly string _fileToCopy;

    private readonly string _whereToPut;

    private readonly FileSystemCore _fileSystemCore;

    public CopyFileCommand(string fileToCopy, string whereToPut, FileSystemCore fileSystemCore)
    {
        _fileToCopy = fileToCopy;
        _whereToPut = whereToPut;
        _fileSystemCore = fileSystemCore;
    }

    public CommandResult Execute()
    {
        // TODO: check on file collision
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(_fileToCopy, _fileSystemCore);
        FindDirectoryResult directoryFindResult =
            _fileSystemCore.State.FindDirectory(_whereToPut, _fileSystemCore);

        if (fileFindResult is not FindFileResult.Success foundFile)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToCopy));
        if (directoryFindResult is not FindDirectoryResult.Success foundDirectory)
            return new CommandResult.Failure(new DirectoryNotFoundFailure(_whereToPut));

        if (_fileSystemCore.State.CopyFile(foundFile.File, foundDirectory.Directory, _fileSystemCore) is false)
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}