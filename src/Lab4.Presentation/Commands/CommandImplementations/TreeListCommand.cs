using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.TreeList;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class TreeListCommand : ICommand
{
    private readonly FormatFileSystemIcons _icons;

    private readonly TextWriter _textWriter;

    private readonly int _maxDepth;

    public TreeListCommand(
        int maxDepth,
        FormatFileSystemIcons formatFileSystemIcons,
        TextWriter textWriter)
    {
        _textWriter = textWriter;
        _maxDepth = maxDepth;
        _icons = formatFileSystemIcons;
    }

    public CommandResult Execute(FileSystemCore fileSystemCore)
    {
        if (fileSystemCore.WorkingDirectory is null)
        {
            return new CommandResult.Failure(new WorkingDirectoryNotFoundFailure());
        }

        IDirectory directory = fileSystemCore.WorkingDirectory;
        var visitor = new FormatFileSystemVisitor(_icons, _maxDepth);

        directory.Accept(visitor);
        _textWriter.WriteLine(visitor.Value);

        return new CommandResult.Success();
    }
}