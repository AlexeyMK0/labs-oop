using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemEntryFormatters;

public interface IFileSystemEntryFormatter
{
    string Format(IFileSystemEntry entry);
}