using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class TreeGotoCommandBuilder : ICommandBuilder, IDestPathRequiredCommandBuilder
{
    private string? _dest;

    public BuildResult Build()
    {
        var missingArgs = new List<string>();
        if (string.IsNullOrEmpty(_dest))
            missingArgs.Add("DestinationPath");

        if (missingArgs.Count > 0)
            return new BuildResult.Failure(missingArgs);

        return new BuildResult.Success(
            new TreeGotoCommand(_dest ?? throw new InvalidOperationException("_dest is null"))); // unreachable
    }

    public IDestPathRequiredCommandBuilder WithDest(string destPath)
    {
        _dest = destPath;
        return this;
    }
}