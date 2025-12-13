using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public class ApplicationContext
{
    public ApplicationContext(IFileSystemState state)
    {
        State = state;
    }

    public IFileSystemState State { get; private set; }

    public IDirectory? WorkingDirectory => FileSystemManager?.WorkingDirectory;

    public IFileSystemManager? FileSystemManager { get; private set; }

    public void UpdateState(IFileSystemState state)
    {
        State = state;
    }

    public void UpdateManager(IFileSystemManager manager)
    {
        FileSystemManager = manager;
    }

    public void Disconnect()
    {
        FileSystemManager = null;
    }

    public IDirectory GetDirectory()
    {
        return WorkingDirectory ?? throw new InvalidOperationException("Directory is null");
    }
}