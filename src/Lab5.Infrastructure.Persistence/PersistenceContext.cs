using Lab5.Application.Interfaces.Persistence;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Infrastructure.Persistence.Config;
using Microsoft.Extensions.Options;

namespace Lab5.Infrastructure.Persistence;

public class PersistenceContext : IPersistenceContext
{
    public PersistenceContext(
        IAccountRepository accounts,
        IAdminSessionRepository adminSessions,
        IUserSessionRepository userSessions,
        IOperationRepository operations,
        IOptions<PersistenceOptions> options)
    {
        Accounts = accounts;
        AdminSessions = adminSessions;
        UserSessions = userSessions;
        Operations = operations;
        SystemPassword = options.Value.SystemPassword;
    }

    public IAccountRepository Accounts { get; }

    public IAdminSessionRepository AdminSessions { get; }

    public IUserSessionRepository UserSessions { get; }

    public IOperationRepository Operations { get; }

    public string SystemPassword { get; }
}