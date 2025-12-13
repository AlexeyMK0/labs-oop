using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems.ResultTypes;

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
        ConnectResult result = applicationContext.Connect(_fileSystem, _connectionPath);

        return result switch
        {
            ConnectResult.NotSupportedOperation => new CommandResult.Failure(
                new AlreadyConnectedFailure(applicationContext.ConnectionDirectory)),
            ConnectResult.Failure failureResult => new CommandResult.Failure(
                new FailDuringConnection(failureResult.Reason)),
            ConnectResult.Success => new CommandResult.Success(),
            _ => throw new InvalidOperationException("Unknown connection failure reason"),
        };
    }
}