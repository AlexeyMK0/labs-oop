using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using System.Text;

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
        var formatter = new IconFormattingVisitor(_fileIcon, _directoryIcon);
        entry.Accept(formatter);
        return formatter.Value;
    }

    // TODO: Maybe make this class public
    private sealed class IconFormattingVisitor : IFileSystemEntryVisitor
    {
        private readonly string _fileIcon;

        private readonly string _directoryIcon;

        private readonly StringBuilder _builder = new();

        public IconFormattingVisitor(string fileIcon, string directoryIcon)
        {
            _fileIcon = fileIcon;
            _directoryIcon = directoryIcon;
        }

        public string Value => _builder.ToString();

        public void Accept(IFile file)
        {
            _builder.AppendLine($"{_fileIcon} {file.Name}");
        }

        public void Accept(IDirectory directory)
        {
            _builder.AppendLine($"{_directoryIcon} {directory.Name}");
        }
    }
}