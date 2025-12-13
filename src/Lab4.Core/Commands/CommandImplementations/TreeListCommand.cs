using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.ResultTypes.FailureReasons.CommonReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemEntryFormatters;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.CommandImplementations;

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

    public CommandResult Execute(ApplicationContext applicationContext)
    {
        IFileSystem? fileSystem = applicationContext.FileSystem;
        if (fileSystem is null)
            return new CommandResult.Failure(new FileSystemDisconnectedFailure());

        IDirectory directory = fileSystem.FindDirectory(applicationContext.WorkingDirectory)
            ?? throw new InvalidOperationException("working directory not found");
        var visitor = new FormatFileSystemVisitor(_icons, _maxDepth);

        directory.Accept(visitor);
        _textWriter.WriteLine(visitor.Value);

        return new CommandResult.Success();
    }
}