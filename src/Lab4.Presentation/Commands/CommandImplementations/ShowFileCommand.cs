using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class ShowFileCommand : ICommand
{
    private readonly IFromStreamWriter _writer;

    private readonly string _fileToShow;

    public ShowFileCommand(IFromStreamWriter writer, string fileToShow)
    {
        _writer = writer;
        _fileToShow = fileToShow;
    }

    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        FindFileManagerResult findFileManagerResult = fileSystemCore.State.GetManager(fileSystemCore);
        if (findFileManagerResult is not FindFileManagerResult.Success foundManager)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        IFileSystemManager manager = foundManager.FileSystemManager;

        IFile? foundFile = manager.FindFile(_fileToShow);
        if (foundFile is null)
            return new CommandResult.Failure(new FileNotFoundFailure(_fileToShow));

        using (Stream fileStream = manager.OpenFileForRead(foundFile))
        {
            _writer.WriteFrom(fileStream);
        }

        return new CommandResult.Success();
    }
}