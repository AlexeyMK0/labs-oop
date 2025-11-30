namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public interface IFileSystemEntry
{
    string AbsolutePath { get; }

    void Accept(IFileSystemEntryVisitor visitor);
}