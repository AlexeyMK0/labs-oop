using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Connect;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class ConnectCommand : ICommand
{
    private readonly IFileSystemBuilder _builder;

    public ConnectCommand(string connectionAddress, IFileSystemBuilder builder)
    {
        _builder = builder.WithPath(connectionAddress);
    }

    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        ConnectResult connectResult = fileSystemCore.State.Connect(_builder, fileSystemCore);

        return connectResult switch
        {
            ConnectResult.Success => new CommandResult.Success(),
            ConnectResult.UnsupportedOperation => new CommandResult.Failure(
                new AlreadyConnectedFailure(fileSystemCore.GetDirectory().AbsolutePath)),
            ConnectResult.Failure failureResult => new CommandResult.Failure(
                new FailDuringConnection(failureResult.Reason)),
            _ => throw new InvalidOperationException("unsupported connect operation"),
        };
    }
}
