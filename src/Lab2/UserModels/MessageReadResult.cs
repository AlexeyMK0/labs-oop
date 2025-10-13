namespace Itmo.ObjectOrientedProgramming.Lab2.UserModels;

public abstract record MessageReadResult
{
    private MessageReadResult() { }

    public sealed record MessageNotFound : MessageReadResult { }

    public sealed record MessageIsAlreadyRead : MessageReadResult { }

    public sealed record Success : MessageReadResult { }
}