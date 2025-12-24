using Lab5.Domain.Sessions;
using SourceKit.Generators.Builder.Annotations;

namespace Lab5.Application.Interfaces.Persistence.Queries;

[GenerateBuilder]
public partial record SessionQuery(SessionId[] SessionIds);