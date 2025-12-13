using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Disconnect;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class DisconnectCommand : ICommand
{
    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        if (!fileSystemCore.State.Disconnect(fileSystemCore))
        {
            return new CommandResult.Failure(new AlreadyDisconnected());
        }

        return new CommandResult.Success();
    }
}