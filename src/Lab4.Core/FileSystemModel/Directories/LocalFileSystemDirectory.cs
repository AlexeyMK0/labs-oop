using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

public class LocalFileSystemDirectory : IDirectory
{
    public string AbsolutePath { get; }

    public string Name => Path.GetFileName(AbsolutePath);

    private LocalFileSystemDirectory(string absolutePath)
    {
        AbsolutePath = absolutePath;
    }

    public static LocalFileSystemDirectory FromAbsolutePath(string absolutePath)
    {
        if (!Path.IsPathRooted(absolutePath))
        {
            throw new ArgumentException($"{nameof(absolutePath)} must be rooted");
        }

        return new LocalFileSystemDirectory(absolutePath);
    }

    public void Accept(IFileSystemEntryVisitor visitor)
    {
        visitor.Accept(this);
    }

    public IEnumerable<IFileSystemEntry> Entries =>
        Directory.EnumerateFiles(AbsolutePath)
            .Select((path, ind) => (IFileSystemEntry)LocalFileSystemFile.FromAbsolutePath(path))
            .Union(
                Directory.EnumerateDirectories(AbsolutePath)
                    .Select((path, ind) => LocalFileSystemDirectory.FromAbsolutePath(path)));
}