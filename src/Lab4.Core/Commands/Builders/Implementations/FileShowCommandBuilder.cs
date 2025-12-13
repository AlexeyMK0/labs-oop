using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class FileShowCommandBuilder : ICommandBuilder, IFileWriterRequiredCommandBuilder,
    ISourcePathRequiredCommandBuilder
{
    private IFromStreamWriter? _fileWriter;

    private string? _sourcePath;

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (_sourcePath is null)
            missingArguments.Add("SourcePath");
        if (_fileWriter is null)
            missingArguments.Add("FileWriter");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new ShowFileCommand(
            _fileWriter ?? throw new ArgumentNullException($"{nameof(_fileWriter)} must not be null"),
            _sourcePath ?? throw new ArgumentNullException($"{nameof(_sourcePath)} must not be null")));
    }

    public ISourcePathRequiredCommandBuilder WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
        return this;
    }

    public IFileWriterRequiredCommandBuilder WithFileWriter(IFromStreamWriter fromStreamWriter)
    {
        _fileWriter = fromStreamWriter;
        return this;
    }
}