using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using System.Text;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileSystemEntryFormatters.Visitors;

public sealed class IconFormattingEntryVisitor : IFileSystemEntryVisitor
{
    private readonly string _fileIcon;

    private readonly string _directoryIcon;

    private readonly StringBuilder _builder = new();

    public IconFormattingEntryVisitor(string fileIcon, string directoryIcon)
    {
        _fileIcon = fileIcon;
        _directoryIcon = directoryIcon;
    }

    public string Value => _builder.ToString();

    public void Accept(IFile file)
    {
        _builder.Append($"{_fileIcon} {file.Name}");
    }

    public void Accept(IDirectory directory)
    {
        _builder.Append($"{_directoryIcon} {directory.Name}");
    }
}