using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class ConnectCommand : ICommand
{
    private readonly IFileSystem _fileSystem;

    private readonly string _connectionPath;

    public ConnectCommand(string connectionAddress, IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
        _connectionPath = connectionAddress;
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        // TODO: Инкапсулировать в appContext.connect
        if (!_fileSystem.DirectoryExists(_connectionPath))
            return new CommandResult.Failure(new DirectoryNotFoundFailure(_connectionPath));

        if (!applicationContext.Connect(_fileSystem, _connectionPath))
            return new CommandResult.Failure(new AlreadyConnectedFailure(applicationContext.ConnectionDirectory));

        applicationContext.Connect(_fileSystem, _connectionPath);
        return new CommandResult.Success();
    }
}