namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.OperationResults;

public abstract record RenameResult
{
    public sealed record Success : RenameResult { }

    public sealed record ProcessingError(string Reason) : RenameResult { }

    public sealed record FileNotFound() : RenameResult { }
}