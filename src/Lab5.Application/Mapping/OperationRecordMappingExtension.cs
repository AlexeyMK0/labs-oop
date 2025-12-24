using Lab5.Application.Contracts.Accounts.Model;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Mapping;

public static class OperationRecordMappingExtension
{
    public static OperationRecordDto MapToDto(this OperationRecord record)
    {
        return new OperationRecordDto(
            record.OperationType,
            record.Time,
            record.AccountId.Value);
    }
}