using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public class ApplicationContext
{
    public IFileSystem? FileSystem { get; private set; }

    public string WorkingDirectory { get; private set; } = string.Empty;

    public string ConnectionDirectory { get; private set; } = string.Empty;

    public bool Connect(IFileSystem fileSystem, string absolutePathToWorkingDirectory)
    {
        if (FileSystem is not null || !fileSystem.DirectoryExists(absolutePathToWorkingDirectory))
        {
            return false;
        }

        FileSystem = fileSystem;
        WorkingDirectory = absolutePathToWorkingDirectory;
        ConnectionDirectory = absolutePathToWorkingDirectory;
        return true;
    }

    public bool Disconnect()
    {
        if (FileSystem is null)
        {
            return false;
        }

        WorkingDirectory = string.Empty;
        ConnectionDirectory = string.Empty;
        FileSystem = null;
        return true;
    }

    public bool ChangeDirectory(string fullPathToDirectory)
    {
        if (FileSystem is null)
        {
            return false;
        }

        WorkingDirectory = fullPathToDirectory;
        return true;
    }
}