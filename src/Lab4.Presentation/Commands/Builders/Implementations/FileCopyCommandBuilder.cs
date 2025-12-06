using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class FileCopyCommandBuilder : ICommandBuilder, ISourcePathRequiredCommandBuilder,
    IDestPathRequiredCommandBuilder
{
    private string? _sourcePath;

    private string? _destPath;

    public BuildResult Build()
    {
        var missingArgs = new List<string>();
        if (string.IsNullOrEmpty(_sourcePath))
            missingArgs.Add("SourcePath");
        if (string.IsNullOrEmpty(_destPath))
            missingArgs.Add("DestinationPath");

        if (missingArgs.Count > 0)
            return new BuildResult.Failure(missingArgs);

        return new BuildResult.Success(
            new CopyFileCommand(
                _sourcePath ?? throw new InvalidOperationException("_source is null"),
                _destPath ?? throw new InvalidOperationException("_dest is null"))); // unreachable
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IDestPathRequiredCommandBuilder WithDest(string destPath)
    {
        _destPath = destPath;
        return this;
    }
}