using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

public abstract record FindDirectoryResult
{
    public sealed record Success(IDirectory Directory) : FindDirectoryResult;

    public sealed record DirectoryNotFound : FindDirectoryResult;

    public sealed record UnsupportedOperation : FindDirectoryResult;
}