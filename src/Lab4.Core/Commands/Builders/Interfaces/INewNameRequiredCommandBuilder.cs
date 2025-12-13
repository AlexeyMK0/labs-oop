namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface INewNameRequiredCommandBuilder : ICommandBuilder
{
    INewNameRequiredCommandBuilder WithNewName(string newName);
}