using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class FileDeleteCommandBuilder : ISourcePathRequiredCommandBuilder, ICommandBuilder
{
    private string? _sourcePath;

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (_sourcePath is null)
            missingArguments.Add("SourcePath");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new DeleteFileCommand(
            _sourcePath ?? throw new ArgumentNullException($"{nameof(_sourcePath)} must not be null")));
    }
}