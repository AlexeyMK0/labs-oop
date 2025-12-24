using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Application.Interfaces.Persistence.Repositories;
using Lab5.Domain.ValueObjects;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly List<OperationRecord> _operations = [];

    public OperationRecord Add(OperationRecord record)
    {
        _operations.Add(record);
        return record;
    }

    public IEnumerable<OperationRecord> Query(OperationQuery query)
    {
        return _operations.Where(record => query.AccountIds is []
            || query.AccountIds.Contains(record.AccountId));
    }
}