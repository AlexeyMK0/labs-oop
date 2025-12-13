namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface ISourcePathRequiredCommandBuilder : ICommandBuilder
{
    ISourcePathRequiredCommandBuilder WithSource(string sourcePath);
}