using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public interface IFileSystemState
{
    FindFileManagerResult GetManager(FileSystemCore core);

    bool Connect(IFileSystemBuilder builder, FileSystemCore core);

    bool Disconnect(FileSystemCore core);
}