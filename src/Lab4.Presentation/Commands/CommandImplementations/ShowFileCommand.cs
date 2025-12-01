using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class ShowFileCommand : ICommand
{
    private readonly IFileWriter _writer;

    private readonly FileSystemCore _fileSystemCore;

    private readonly string _fileToShow;

    public ShowFileCommand(IFileWriter writer, FileSystemCore fileSystemCore, string fileToShow)
    {
        _writer = writer;
        _fileSystemCore = fileSystemCore;
        _fileToShow = fileToShow;
    }

    public CommandResult Execute()
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(_fileToShow, _fileSystemCore);

        if (fileFindResult is FindFileResult.UnsupportedOperation)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        if (fileFindResult is not FindFileResult.Success foundFile)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToShow));

        _writer.WriteFile(foundFile.File);
        return new CommandResult.Success();
    }
}