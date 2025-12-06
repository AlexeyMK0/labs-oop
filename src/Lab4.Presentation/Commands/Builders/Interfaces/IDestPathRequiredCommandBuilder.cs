namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface IDestPathRequiredCommandBuilder : ICommandBuilder
{
    IDestPathRequiredCommandBuilder WithDest(string destPath);
}