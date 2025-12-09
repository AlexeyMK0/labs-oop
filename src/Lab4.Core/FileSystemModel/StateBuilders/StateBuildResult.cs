using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public abstract record StateBuildResult
{
    public sealed record Success(IFileSystemState State) : StateBuildResult;

    public sealed record Failure(string Reason) : StateBuildResult;
}