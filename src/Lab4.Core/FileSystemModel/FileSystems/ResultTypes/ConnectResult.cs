namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems.ResultTypes;

public abstract record ConnectResult
{
    public sealed record Success() : ConnectResult { }

    public sealed record Failure(string Reason) : ConnectResult { }

    public sealed record NotSupportedOperation() : ConnectResult { }
}