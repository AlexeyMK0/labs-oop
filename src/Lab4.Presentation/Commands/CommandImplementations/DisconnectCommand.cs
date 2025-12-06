using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class DisconnectCommand : ICommand
{
    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        if (fileSystemCore.State.Disconnect(fileSystemCore))
        {
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());
        }

        return new CommandResult.Success();
    }
}