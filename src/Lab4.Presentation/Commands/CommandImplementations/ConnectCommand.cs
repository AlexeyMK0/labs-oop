using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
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
        if (fileSystemCore.State.Connect(_builder, fileSystemCore) is false)
        {
            return new CommandResult.Failure(new AlreadyConnectedFailure(fileSystemCore.GetDirectory().AbsolutePath));
        }

        return new CommandResult.Success();
    }
}