using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public class FileSystemDisconnectedState : IFileSystemState
{
    public IDirectory? WorkingDirectory => null;

    public FindFileManagerResult GetManager(FileSystemCore core)
    {
        return new FindFileManagerResult.UnsupportedOperation();
    }

    public ConnectResult Connect(IFileSystemBuilder builder, FileSystemCore core)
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

    public bool Disconnect(FileSystemCore core)
    {
        return false;
    }

    public bool ChangeDirectory(IDirectory newDirectory, FileSystemCore core)
    {
        return false;
    }

    public bool MoveFile(IFile moveTarget, IDirectory destinationFolder, FileSystemCore core)
    {
        return false;
    }

    public bool CopyFile(IFile copyTarget, IDirectory destinationFolder, FileSystemCore core)
    {
        return false;
    }

    public FindFileResult FindFile(string path, FileSystemCore core)
    {
        return new FindFileResult.UnsupportedOperation();
    }

    public FindDirectoryResult FindDirectory(string path, FileSystemCore core)
    {
        return new FindDirectoryResult.UnsupportedOperation();
    }

    public bool DeleteFile(IFile deleteTarget, FileSystemCore core)
    {
        return false;
    }

    public bool RenameFile(IFile renameTarget, string newFileName, FileSystemCore core)
    {
        return false;
    }
}