using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public class FileSystemDisconnectedState : IFileSystemState
{
    public FindFileManagerResult GetManager(ApplicationContext core)
    {
        return new FindFileManagerResult.UnsupportedOperation();
    }

    public ConnectResult Connect(IFileSystemBuilder builder, ApplicationContext core)
    {
        StateBuildResult result = builder.Build(core);
        switch (result)
        {
            case StateBuildResult.Success success:
                core.UpdateState(success.State);
                return new ConnectResult.Success();
            case StateBuildResult.Failure failure:
                return new ConnectResult.Failure(failure.Reason);
            default:
                throw new InvalidOperationException();
        }
    }

    public bool Disconnect(ApplicationContext core)
    {
        return false;
    }
}