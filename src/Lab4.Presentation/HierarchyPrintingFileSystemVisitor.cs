using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class HierarchyPrintingFileSystemVisitor : IFileSystemEntryVisitor, IFileSystemEntryFormatter
{
    private readonly StringBuilder _builder = new();

    private readonly IFileSystemEntryFormatter _formatter;

    private readonly int _maxDepth;

    private readonly char _tabIcon;

    private int _currentDepth = 0;

    public HierarchyPrintingFileSystemVisitor(char tabIcon, IFileSystemEntryFormatter formatter, int maxDepth = int.MaxValue)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDepth, nameof(maxDepth));

        _formatter = formatter;
        _maxDepth = maxDepth;
        _tabIcon = tabIcon;
    }

    public string Value => _builder.ToString();

    public void Accept(IFile file)
    {
        _builder.Append(_tabIcon, _currentDepth);
        _builder.AppendLine(_formatter.Format(file));
    }

    public void Accept(IDirectory directory)
    {
        _builder.Append(_tabIcon, _currentDepth);
        _builder.AppendLine(_formatter.Format(directory));
        if (_currentDepth >= _maxDepth)
            return;

        _currentDepth++;
        foreach (IFileSystemEntry fileSystemEntry in directory.Entries)
        {
            fileSystemEntry.Accept(this);
        }

        _currentDepth--;
    }

    public string Format(IFileSystemEntry entry)
    {
        Reset();
        entry.Accept(this);
        return Value;
    }

    private void Reset()
    {
        _builder.Clear();
        _currentDepth = 0;
    }
}