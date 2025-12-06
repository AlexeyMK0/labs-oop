using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class FileMoveCommandBuilder : ISourcePathRequiredCommandBuilder, IDestPathRequiredCommandBuilder
{
    private string? _source;

    private string? _dest;

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (string.IsNullOrEmpty(_source))
            missingArguments.Add("SourcePath");
        if (string.IsNullOrEmpty(_dest))
            missingArguments.Add("DestPath");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new MoveFileCommand(
            _source ?? throw new ArgumentNullException("Source path can't be null"),
            _dest ?? throw new NullReferenceException("Destination path can't be null")));
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _source = sourcePath;
        return this;
    }

    public IDestPathRequiredCommandBuilder WithDest(string destPath)
    {
        _dest = destPath;
        return this;
    }
}