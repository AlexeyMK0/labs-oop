using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Domain.Sessions;

namespace Lab5.Application.Interfaces.Persistence.Repositories;

public interface IUserSessionRepository
{
    UserSession Add(UserSession userSession);

    IEnumerable<UserSession> Query(SessionQuery query);
}