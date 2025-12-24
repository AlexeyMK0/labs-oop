using Lab5.Application.Contracts.Sessions;
using Lab5.Application.Contracts.Sessions.Operations;
using Lab5.Application.Interfaces.Persistence;
using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Mapping;
using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Services;

public class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;

    public SessionService(IPersistenceContext context)
    {
        _context = context;
    }

    public CreateUserSession.Response CreateUserSession(CreateUserSession.Request request)
    {
        var pinCode = new PinCode(request.PinCode);
        var accountId = new AccountId(request.AccountId);

        Account? account = _context.Accounts
            .Query(AccountQuery.Build(builder => builder.WithAccountId(accountId)))
            .SingleOrDefault();

        if (account is null)
            return new CreateUserSession.Response.Failure($"Account {accountId.Value} not found");

        if (account.PinCode != pinCode)
            return new CreateUserSession.Response.Failure("Wrong pin code");

        var session = new UserSession(SessionId.Default, accountId);
        session = _context.UserSessions.Add(session);
        return new CreateUserSession.Response.Success(session.MapToDto());
    }

    public CreateAdminSession.Response CreateAdminSession(CreateAdminSession.Request request)
    {
        if (_context.SystemPassword != request.SystemPassword)
        {
            return new CreateAdminSession.Response.Failure("Wrong password");
        }

        var adminSession = new AdminSession(SessionId.Default);
        adminSession = _context.AdminSessions.Add(adminSession);

        return new CreateAdminSession.Response.Success(adminSession.MapToDto());
    }
}