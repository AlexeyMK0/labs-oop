using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Factories;

public class ConsoleByDefaultTreeListCommandBuilderFactory : ITreeListCommandBuilderFactory
{
    public TreeListCommandBuilder Create()
    {
        var builder = new TreeListCommandBuilder();
        builder.WithTextWriter(Console.Out);
        return builder;
    }
}