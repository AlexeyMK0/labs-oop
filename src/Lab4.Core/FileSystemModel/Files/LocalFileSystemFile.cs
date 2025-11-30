namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

public class LocalFileSystemFile : IFile
{
    // TODO: better way of existence validation
    private LocalFileSystemFile(string absolutePathToFile)
    {
        AbsolutePath = absolutePathToFile;
    }

    public static LocalFileSystemFile FromAbsolutePath(string absolutePath)
    {
        if (!Path.IsPathRooted(absolutePath))
        {
            throw new ArgumentException("Absolute path must be rooted", nameof(absolutePath));
        }

        return new LocalFileSystemFile(absolutePath);
    }

    public string AbsolutePath { get; }

    public string Name => Path.GetFileName(AbsolutePath);

    public void Accept(IFileSystemEntryVisitor visitor)
    {
        throw new NotImplementedException();
    }
}