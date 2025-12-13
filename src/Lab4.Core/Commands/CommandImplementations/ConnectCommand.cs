using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Connect;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class ConnectCommand : ICommand
{
    private readonly IFileSystemBuilder _builder;

    public ConnectCommand(string connectionAddress, IFileSystemBuilder builder)
    {
        _builder = builder.WithPath(connectionAddress);
    }

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        ConnectResult connectResult = applicationContext.State.Connect(_builder, applicationContext);

        return connectResult switch
        {
            ConnectResult.Success => new CommandResult.Success(),
            ConnectResult.UnsupportedOperation => new CommandResult.Failure(
                new AlreadyConnectedFailure(applicationContext.GetDirectory().AbsolutePath)),
            ConnectResult.Failure failureResult => new CommandResult.Failure(
                new FailDuringConnection(failureResult.Reason)),
            _ => throw new InvalidOperationException("unsupported connect operation"),
        };
    }
}
