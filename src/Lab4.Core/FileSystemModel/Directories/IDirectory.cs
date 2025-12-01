namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

public interface IDirectory : IFileSystemEntry
{
    IEnumerable<IFileSystemEntry> Entries { get; }
}