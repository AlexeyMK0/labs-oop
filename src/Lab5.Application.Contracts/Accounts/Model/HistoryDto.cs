namespace Lab5.Application.Contracts.Accounts.Model;

public record HistoryDto(IEnumerable<OperationRecordDto> Records);