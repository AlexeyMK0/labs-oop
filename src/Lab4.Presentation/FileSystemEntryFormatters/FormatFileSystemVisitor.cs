using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;

public class FormatFileSystemVisitor : IFileSystemEntryVisitor, IFileSystemEntryFormatter
{
    private readonly StringBuilder _builder = new();

    private readonly FormatFileSystemIcons _icons;

    private readonly int _maxDepth;

    private int _currentDepth = 0;

    public FormatFileSystemVisitor(FormatFileSystemIcons icons, int maxDepth = int.MaxValue)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxDepth, nameof(maxDepth));
        _icons = icons;
        _maxDepth = maxDepth;
    }

    public string Value => _builder.ToString();

    public void Accept(IFile file)
    {
        AppendNTimes(_icons.TabIcon, _currentDepth);
        _builder.AppendLine($"{_icons.FileIcon} {file.Name}");
    }

    public void Accept(IDirectory directory)
    {
        AppendNTimes(_icons.TabIcon, _currentDepth);
        _builder.AppendLine($"{_icons.DirectoryIcon} {directory.Name}");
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

    private void AppendNTimes(string value, int n)
    {
        for (int i = 0; i < n; i++)
        {
            _builder.Append(value);
        }
    }
}