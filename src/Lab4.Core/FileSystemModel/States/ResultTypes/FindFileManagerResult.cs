using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

public abstract record FindFileManagerResult
{
    public sealed record Success(IFileSystemManager FileSystemManager) : FindFileManagerResult;

    public sealed record UnsupportedOperation : FindFileManagerResult;
}