namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface ISourcePathRequiredCommandBuilder : ICommandBuilder
{
    ISourcePathRequiredCommandBuilder WithSource(string sourcePath);
}