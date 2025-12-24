using Lab5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Lab5.Application.Interfaces.Persistence.Queries;

[GenerateBuilder]
public sealed partial record OperationQuery(AccountId[] AccountIds);