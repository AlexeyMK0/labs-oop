using Lab5.Domain.Accounts;
using SourceKit.Generators.Builder.Annotations;

namespace Lab5.Application.Interfaces.Persistence.Queries;

[GenerateBuilder]
public partial record AccountQuery(AccountId[] AccountIds);