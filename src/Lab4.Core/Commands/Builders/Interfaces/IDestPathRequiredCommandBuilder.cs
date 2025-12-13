namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface IDestPathRequiredCommandBuilder : ICommandBuilder
{
    IDestPathRequiredCommandBuilder WithDest(string destPath);
}