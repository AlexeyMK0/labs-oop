namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface IDepthRequiredCommandBuilder : ICommandBuilder
{
    IDepthRequiredCommandBuilder WithDepth(int depth);
}