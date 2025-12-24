using Lab5.Application.Contracts.Sessions.Model;

namespace Lab5.Application.Contracts.Sessions.Operations;

public static class CreateAdminSession
{
    public record Request(string SystemPassword);

    public abstract record Response
    {
        public sealed record Success(AdminSessionDto AdminSession) : Response;

        public sealed record Failure(string Message) : Response;
    }
}