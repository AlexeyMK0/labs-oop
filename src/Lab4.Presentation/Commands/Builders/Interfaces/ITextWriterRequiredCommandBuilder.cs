namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface ITextWriterRequiredCommandBuilder : ICommandBuilder
{
    ITextWriterRequiredCommandBuilder WithTextWriter(TextWriter textWriter);
}