using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public interface IFileSystemState
{
    FindFileManagerResult GetManager(ApplicationContext core);

    ConnectResult Connect(IFileSystemBuilder builder, ApplicationContext core);

    bool Disconnect(ApplicationContext core);
}