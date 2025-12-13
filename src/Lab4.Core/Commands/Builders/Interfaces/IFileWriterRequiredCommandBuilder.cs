using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface IFileWriterRequiredCommandBuilder : ICommandBuilder
{
    IFileWriterRequiredCommandBuilder WithFileWriter(IFromStreamWriter fromStreamWriter);
}