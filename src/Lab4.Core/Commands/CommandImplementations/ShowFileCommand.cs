using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class ShowFileCommand : ICommand
{
    private readonly IFromStreamWriter _writer;

    private readonly string _fileToShow;

    public ShowFileCommand(IFromStreamWriter writer, string fileToShow)
    {
        _writer = writer;
        _fileToShow = fileToShow;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        string fullPathToFile = fileSystem.AssurePathIsFull(_fileToShow, applicationContext.WorkingDirectory);
        if (!fileSystem.FileExists(fullPathToFile))
            return new CommandResult.Failure(new FileNotFoundFailure(fullPathToFile));

        using (Stream fileStream = fileSystem.OpenFileForRead(fullPathToFile))
        {
            _writer.WriteFrom(fileStream);
        }

        return new CommandResult.Success();
    }
}