using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public class ConnectedToLocalFileSystemState : IFileSystemState
{
    public ConnectedToLocalFileSystemState(IFileSystemManager manager, ApplicationContext core)
    {
        core.UpdateManager(manager);
    }

    public ConnectResult Connect(IFileSystemBuilder builder, ApplicationContext core)
    {
        return new ConnectResult.UnsupportedOperation();
    }

    public bool Disconnect(ApplicationContext core)
    {
        core.UpdateState(new FileSystemDisconnectedState());
        core.Disconnect();
        return true;
    }

    public FindFileManagerResult GetManager(ApplicationContext core)
    {
        IFileSystemManager? manager = core.FileSystemManager;
        return manager is null
            ? new FindFileManagerResult.UnsupportedOperation()
            : new FindFileManagerResult.Success(manager);
    }
}