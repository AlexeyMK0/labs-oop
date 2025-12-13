using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class MoveFileCommand : ICommand
{
    private readonly string _fileToMove;

    private readonly string _whereToPut;

    public MoveFileCommand(string fileToMove, string whereToPut)
    {
        _fileToMove = fileToMove;
        _whereToPut = whereToPut;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        string fullPathToFile = fileSystem.AssurePathIsFull(_fileToMove, applicationContext.WorkingDirectory);
        if (!fileSystem.FileExists(fullPathToFile))
            return new CommandResult.Failure(new FileNotFoundFailure(fullPathToFile));

        string fullPathToDirectory = fileSystem.AssurePathIsFull(_whereToPut, applicationContext.WorkingDirectory);
        if (!fileSystem.DirectoryExists(fullPathToDirectory))
            return new CommandResult.Failure(new DirectoryNotFoundFailure(fullPathToDirectory));

        string newFileName = fileSystem.AssurePathIsFull(fileSystem.GetFileName(fullPathToFile), fullPathToDirectory);
        if (fileSystem.FileExists(newFileName))
            return new CommandResult.Failure(new FileAlreadyExistsFailure(newFileName));

        fileSystem.MoveFile(fullPathToFile, newFileName);
        return new CommandResult.Success();
    }
}