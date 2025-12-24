using Lab5.Application.Contracts.Sessions.Model;
using Lab5.Domain.Sessions;

namespace Lab5.Application.Mapping;

public static class UserSessionMappingExtension
{
    public static UserSessionDto MapToDto(this UserSession userSession)
    {
        return new UserSessionDto(userSession.AccountId.Value, userSession.Id.Value);
    }
}