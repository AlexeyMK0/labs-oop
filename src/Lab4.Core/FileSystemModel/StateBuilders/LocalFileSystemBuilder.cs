using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public class LocalFileSystemBuilder : IFileSystemBuilder
{
    private string? _path;

    public IFileSystemState Build(FileSystemCore core)
    {
        string path = _path ?? throw new NullReferenceException($"{nameof(_path)} is null");
        return new ConnectedToLocalFileSystemState(new LocalFileSystemManager(path), core);
    }

    public IFileSystemBuilder WithPath(string path)
    {
        _path = path;
        return this;
    }
}