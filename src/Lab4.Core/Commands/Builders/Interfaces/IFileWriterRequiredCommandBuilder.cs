using Itmo.ObjectOrientedProgramming.Lab4.Core.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface IFileWriterRequiredCommandBuilder : ICommandBuilder
{
    IFileWriterRequiredCommandBuilder WithFileWriter(IFromStreamWriter fromStreamWriter);
}