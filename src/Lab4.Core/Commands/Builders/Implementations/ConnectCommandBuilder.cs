using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;

public class ConnectCommandBuilder : ISourcePathRequiredCommandBuilder, IFileSystemRequiredBuilder
{
    private string? _sourcePath;

    private IFileSystem? _fileSystem;

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (_fileSystem is null)
            missingArguments.Add("FileSystemBuilder");
        if (_sourcePath is null)
            missingArguments.Add("SourcePath");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new ConnectCommand(
            _sourcePath ?? throw new ArgumentNullException($"{nameof(_sourcePath)} must not be null"),
            _fileSystem ?? throw new ArgumentNullException($"{nameof(_fileSystem)} must not be null")));
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IFileSystemRequiredBuilder WithFileSystem(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
        return this;
    }
}