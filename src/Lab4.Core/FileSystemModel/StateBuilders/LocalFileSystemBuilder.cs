using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public class LocalFileSystemBuilder : IFileSystemBuilder
{
    private string? _path;

    public StateBuildResult Build(ApplicationContext core)
    {
        string path = _path ?? throw new ArgumentException($"{nameof(_path)} is null");
        var fileSystemManager = new LocalFileSystemManager();
        if (!fileSystemManager.TryConnectTo(path))
        {
            return new StateBuildResult.Failure("Couldn't connect by path: " + path);
        }

        return new StateBuildResult.Success(new ConnectedToLocalFileSystemState(fileSystemManager, core));
    }

    public IFileSystemBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }
}