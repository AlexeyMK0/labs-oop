using Lab5.Application.Contracts.Accounts.Model;

namespace Lab5.Application.Contracts.Accounts.Operations;

public static class OperationHistory
{
    public sealed record Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(HistoryDto HistoryDto) : Response;

        public sealed record Failure(string Message) : Response;
    }
}