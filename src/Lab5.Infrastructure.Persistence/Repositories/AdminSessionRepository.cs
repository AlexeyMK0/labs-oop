using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Domain.Sessions;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class AdminSessionRepository : IAdminSessionRepository
{
    private readonly Dictionary<SessionId, AdminSession> _values = [];

    public AdminSession Add(AdminSession adminSession)
    {
        adminSession = new AdminSession(new SessionId(Guid.NewGuid()));
        _values[adminSession.Id] = adminSession;
        return adminSession;
    }

    public IEnumerable<AdminSession> Query(SessionQuery query)
    {
        return _values.Values
            .Where(session => query.SessionIds is [] || query.SessionIds.Contains(session.Id));
    }
}