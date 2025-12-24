using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Domain.Sessions;

namespace Lab5.Application.Interfaces.Persistence.Repositories;

public interface IAdminSessionRepository
{
    AdminSession Add(AdminSession adminSession);

    IEnumerable<AdminSession> Query(SessionQuery query);
}