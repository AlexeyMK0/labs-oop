using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class ConnectCommandBuilder : ISourcePathRequiredCommandBuilder, IFileSystemBuilderRequiredBuilder
{
    private string? _sourcePath;

    private IFileSystemBuilder? _fileSystemBuilder;

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (_fileSystemBuilder is null)
            missingArguments.Add("FileSystemBuilder");
        if (_sourcePath is null)
            missingArguments.Add("SourcePath");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new ConnectCommand(
            _sourcePath ?? throw new ArgumentNullException($"{nameof(_sourcePath)} must not be null"),
            _fileSystemBuilder ?? throw new ArgumentNullException($"{nameof(_fileSystemBuilder)} must not be null")));
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IFileSystemBuilderRequiredBuilder WithFileSystemBuilder(IFileSystemBuilder fileSystemBuilder)
    {
        _fileSystemBuilder = fileSystemBuilder;
        return this;
    }
}