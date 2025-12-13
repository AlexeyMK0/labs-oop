using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;

public class ConsoleByDefaultTreeListCommandBuilderFactory : ICommandBuilderFactory<TreeListCommandBuilder>
{
    public TreeListCommandBuilder Create()
    {
        var builder = new TreeListCommandBuilder();
        builder.WithTextWriter(Console.Out);
        return builder;
    }
}