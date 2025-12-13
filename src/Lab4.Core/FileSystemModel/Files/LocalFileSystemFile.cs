namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

public class LocalFileSystemFile : IFile
{
    private LocalFileSystemFile(string absolutePathToFile)
    {
        AbsolutePath = absolutePathToFile;
    }

    public static LocalFileSystemFile FromAbsolutePath(string absolutePath)
    {
        return new LocalFileSystemFile(absolutePath);
    }

    public string AbsolutePath { get; }

    public string Name => Path.GetFileName(AbsolutePath);

    public void Accept(IFileSystemEntryVisitor visitor)
    {
        visitor.Accept(this);
    }
}