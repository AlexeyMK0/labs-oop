namespace Lab5.Application.Contracts.Accounts.Model;

public record OperationRecordDto(string OperationType, DateTimeOffset Time, long AccountId);