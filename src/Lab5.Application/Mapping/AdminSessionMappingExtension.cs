using Lab5.Application.Contracts.Sessions.Model;
using Lab5.Domain.Sessions;

namespace Lab5.Application.Mapping;

public static class AdminSessionMappingExtension
{
    public static AdminSessionDto MapToDto(this AdminSession adminSession)
    {
        return new AdminSessionDto(adminSession.Id.Value);
    }
}