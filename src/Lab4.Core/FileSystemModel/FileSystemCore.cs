using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public class FileSystemCore
{
    public FileSystemCore(IFileSystemState state)
    {
        State = state;
    }

    public IFileSystemState State { get; private set; }

    public IDirectory? WorkingDirectory { get; private set; }

    public void UpdateState(IFileSystemState state)
    {
        State = state;
    }

    public void UpdateDirectory(IDirectory directory)
    {
        WorkingDirectory = directory;
    }
}