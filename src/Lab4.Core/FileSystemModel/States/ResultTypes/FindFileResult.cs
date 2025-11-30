using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

public abstract record FindFileResult
{
    public sealed record Success(IFile File) : FindFileResult;

    public sealed record FileNotFound : FindFileResult;

    public sealed record UnsupportedOperation : FindFileResult;
}