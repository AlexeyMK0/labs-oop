using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.Disconnect;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

public class DisconnectCommand : ICommand
{
    public CommandResult Execute(ApplicationContext applicationContext)
    {
        if (!applicationContext.State.Disconnect(applicationContext))
        {
            return new CommandResult.Failure(new AlreadyDisconnected());
        }

        return new CommandResult.Success();
    }
}