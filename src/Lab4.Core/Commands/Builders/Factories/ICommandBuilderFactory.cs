namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;

public interface ICommandBuilderFactory<TBuilder>
    where TBuilder : ICommandBuilder
{
    TBuilder Create();
}