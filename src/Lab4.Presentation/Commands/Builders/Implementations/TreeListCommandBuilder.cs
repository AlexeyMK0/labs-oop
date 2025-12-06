using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

public class TreeListCommandBuilder : IDepthRequiredCommandBuilder, ITextWriterRequiredCommandBuilder
{
    private int? _depth;

    private TextWriter? _textWriter;

    public BuildResult Build()
    {
        var missingArguments = new List<string>();
        if (_depth is null)
            missingArguments.Add("Depth");
        if (_textWriter is null)
            missingArguments.Add("TextWriter");

        if (missingArguments.Count > 0)
            return new BuildResult.Failure(missingArguments);

        return new BuildResult.Success(new TreeListCommand(
            _depth ?? throw new NullReferenceException($"{nameof(_depth)} is required)."),
            ' ',
            new IconFileSystemEntryFormatter("f", "d"),
            _textWriter ?? throw new NullReferenceException($"{nameof(_textWriter)} is required.")));
    }

    public ITextWriterRequiredCommandBuilder WithTextWriter(TextWriter textWriter)
    {
        _textWriter = textWriter;
        return this;
    }

    public IDepthRequiredCommandBuilder WithDepth(int depth)
    {
        _depth = depth;
        return this;
    }
}