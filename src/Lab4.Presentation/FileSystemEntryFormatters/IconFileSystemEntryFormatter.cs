using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters.Visitors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters;

public class IconFileSystemEntryFormatter : IFileSystemEntryFormatter
{
    private readonly string _fileIcon;

    private readonly string _directoryIcon;

    public IconFileSystemEntryFormatter(string fileIcon, string directoryIcon)
    {
        _fileIcon = fileIcon;
        _directoryIcon = directoryIcon;
    }

    public string Format(IFileSystemEntry entry)
    {
        var formatter = new IconFormattingEntryVisitor(_fileIcon, _directoryIcon);
        entry.Accept(formatter);
        return formatter.Value;
    }
}