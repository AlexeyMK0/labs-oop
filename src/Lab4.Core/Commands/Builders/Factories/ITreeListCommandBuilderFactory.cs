using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;

public interface ITreeListCommandBuilderFactory
{
    TreeListCommandBuilder Create();
}