namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

public interface IFile : IFileSystemEntry
{
    string Name { get; }
}