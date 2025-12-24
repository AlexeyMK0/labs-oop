using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Domain.Sessions;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class UserSessionRepository : IUserSessionRepository
{
    private readonly Dictionary<SessionId, UserSession> _values = [];

    public UserSession Add(UserSession userSession)
    {
        userSession = new UserSession(new SessionId(Guid.NewGuid()), userSession.AccountId);
        _values.Add(userSession.Id, userSession);
        return userSession;
    }

    public IEnumerable<UserSession> Query(SessionQuery query)
    {
        return _values.Values
            .Where(session => query.SessionIds is [] || query.SessionIds.Contains(session.Id));
    }
}