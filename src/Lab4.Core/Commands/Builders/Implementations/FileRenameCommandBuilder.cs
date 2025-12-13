using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class FileRenameCommandBuilder : ICommandBuilder, ISourcePathRequiredCommandBuilder, INewNameRequiredCommandBuilder
{
    private string? _sourcePath;

    private string? _newName;

    public BuildResult Build()
    {
        var missingArgs = new List<string>();
        if (string.IsNullOrEmpty(_sourcePath))
            missingArgs.Add("SourcePath");
        if (string.IsNullOrEmpty(_newName))
            missingArgs.Add("NewName");

        if (missingArgs.Count > 0)
            return new BuildResult.Failure(missingArgs);

        return new BuildResult.Success(
            new RenameFileCommand(
                _sourcePath ?? throw new InvalidOperationException("SourcePath is null"),
                _newName ?? throw new InvalidOperationException("New name is null"))); // unreachable exception
    }

    public INewNameRequiredCommandBuilder WithNewName(string newName)
    {
        _newName = newName;
        return this;
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }
}