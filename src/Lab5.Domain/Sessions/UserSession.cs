using Lab5.Domain.Accounts;

namespace Lab5.Domain.Sessions;

public sealed record UserSession(SessionId Id, AccountId AccountId);