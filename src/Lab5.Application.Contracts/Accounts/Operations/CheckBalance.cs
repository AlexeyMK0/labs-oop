using Lab5.Application.Contracts.Accounts.Model;

namespace Lab5.Application.Contracts.Accounts.Operations;

public static class CheckBalance
{
    public sealed record Request(Guid SessionId);

    public abstract record Response
    {
        public sealed record Success(BalanceDto Balance) : Response;

        public sealed record Failure(string Message) : Response;
    }
}