namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public interface IFileSystemEntry
{
    string AbsolutePath { get; }

    string Name { get; }

    void Accept(IFileSystemEntryVisitor visitor);
}