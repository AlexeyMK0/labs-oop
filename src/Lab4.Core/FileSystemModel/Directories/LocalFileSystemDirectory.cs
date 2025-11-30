namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

public class LocalFileSystemDirectory : IDirectory
{
    public string AbsolutePath { get; }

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
        throw new NotImplementedException();
    }

    public IEnumerable<IFileSystemEntry> GetEntries()
    {
        throw new NotImplementedException();
    }
}