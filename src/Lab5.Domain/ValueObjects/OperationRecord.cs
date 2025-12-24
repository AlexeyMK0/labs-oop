using Lab5.Domain.Accounts;
using Lab5.Domain.Sessions;

namespace Lab5.Domain.ValueObjects;

public record OperationRecord(string OperationType, DateTimeOffset Time, AccountId AccountId, SessionId SessionId);