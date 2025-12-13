namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface ITextWriterRequiredCommandBuilder : ICommandBuilder
{
    ITextWriterRequiredCommandBuilder WithTextWriter(TextWriter textWriter);
}