namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface IDepthRequiredCommandBuilder : ICommandBuilder
{
    IDepthRequiredCommandBuilder WithDepth(int depth);
}