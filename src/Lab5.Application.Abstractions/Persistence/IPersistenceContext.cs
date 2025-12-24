using Lab5.Application.Interfaces.Persistence.Repositories;

namespace Lab5.Application.Interfaces.Persistence;

public interface IPersistenceContext
{
    IAccountRepository Accounts { get; }

    IAdminSessionRepository AdminSessions { get; }

    IUserSessionRepository UserSessions { get; }

    IOperationRepository Operations { get; }

    string SystemPassword { get; }
}