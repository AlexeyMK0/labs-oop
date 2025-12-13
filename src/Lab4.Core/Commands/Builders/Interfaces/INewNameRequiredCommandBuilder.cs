namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface INewNameRequiredCommandBuilder : ICommandBuilder
{
    INewNameRequiredCommandBuilder WithNewName(string newName);
}