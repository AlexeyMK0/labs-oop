using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;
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

    public IPathResolver? PathResolver { get; private set; }

    public void Disconnect()
    {
        WorkingDirectory = null;
        PathResolver = null;
    }

    public void UpdateState(IFileSystemState state)
    {
        State = state;
    }

    public void UpdateDirectory(IDirectory directory)
    {
        WorkingDirectory = directory;
    }

    public void UpdateResolver(IPathResolver resolver)
    {
        PathResolver = resolver;
    }

    public IDirectory GetDirectory()
    {
        return WorkingDirectory ?? throw new InvalidOperationException("Directory is null");
    }
}