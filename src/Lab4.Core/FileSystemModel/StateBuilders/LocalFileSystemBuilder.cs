using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public class LocalFileSystemBuilder : IFileSystemBuilder
{
    private readonly IPathResolver _resolver;

    private string? _path;

    public LocalFileSystemBuilder(IPathResolver resolver)
    {
        _resolver = resolver;
    }

    public IFileSystemState Build(FileSystemCore core)
    {
        string path = _path ?? throw new NullReferenceException($"{nameof(_path)} is null");
        return new ConnectedToLocalFileSystemState(LocalFileSystemDirectory.FromAbsolutePath(path), _resolver, core);
    }

    public IFileSystemBuilder WithPath(string path)
    {
        if (!_resolver.IsRooted(path))
        {
            throw new ArgumentException($"{nameof(path)} is not rooted");
        }

        _path = path;
        return this;
    }
}