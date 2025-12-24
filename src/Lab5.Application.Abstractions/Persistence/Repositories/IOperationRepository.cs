using Lab5.Application.Interfaces.Persistence.Queries;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.Interfaces.Persistence.Repositories;

public interface IOperationRepository
{
    OperationRecord Add(OperationRecord record);

    IEnumerable<OperationRecord> Query(OperationQuery query);
}