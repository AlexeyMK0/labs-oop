namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

public abstract record ConnectResult
{
    public sealed record Success : ConnectResult { }

    public sealed record Failure(string Reason) : ConnectResult { }

    public sealed record UnsupportedOperation : ConnectResult { }
}