using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class DisconnectCommand : ICommand
{
    private readonly FileSystemCore _core;

    public DisconnectCommand(FileSystemCore core)
    {
        _core = core;
    }

    public CommandResult Execute()
    {
        if (_core.State.Disconnect(_core))
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}