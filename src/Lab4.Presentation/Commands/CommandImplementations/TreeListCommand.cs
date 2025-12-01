using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.TreeList;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.CommandImplementations;

public class TreeListCommand : ICommand
{
    private readonly char _tabIcon;

    private readonly IFileSystemEntryFormatter _formatter;

    private readonly FileSystemCore _core;

    private readonly TextWriter _textWriter;

    private readonly int _maxDepth;

    public TreeListCommand(
        int maxDepth,
        char tabIcon,
        IFileSystemEntryFormatter formatter,
        FileSystemCore core,
        TextWriter textWriter)
    {
        _tabIcon = tabIcon;
        _formatter = formatter;
        _core = core;
        _textWriter = textWriter;
        _maxDepth = maxDepth;
    }

    public CommandResult Execute()
    {
        if (_core.WorkingDirectory is null)
        {
            return new CommandResult.Failure(new WorkingDirectoryNotFoundFailure());
        }

        IDirectory directory = _core.WorkingDirectory;
        var visitor = new HierarchyPrintingFileSystemVisitor(_tabIcon, _formatter, _maxDepth);

        directory.Accept(visitor);
        _textWriter.WriteLine(visitor.Value);

        return new CommandResult.Success();
    }
}