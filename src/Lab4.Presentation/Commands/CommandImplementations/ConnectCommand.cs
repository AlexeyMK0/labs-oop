using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Connect;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class ConnectCommand : ICommand
{
    private readonly IFileSystemBuilder _builder;

    private readonly FileSystemCore _core;

    public ConnectCommand(string connectionAddress, IFileSystemBuilder builder,  FileSystemCore core)
    {
        _builder = builder.WithPath(connectionAddress);
        _core = core;
    }

    public CommandResult Execute()
    {
        if (_core.State.Connect(_builder, _core) is false)
        {
            return new CommandResult.Failure(new AlreadyConnectedFailure(_core.GetDirectory().AbsolutePath));
        }

        return new CommandResult.Success();
    }
}