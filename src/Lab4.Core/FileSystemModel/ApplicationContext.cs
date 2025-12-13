using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public class ApplicationContext
{
    public IFileSystem? FileSystem { get; private set; }

    public string WorkingDirectory { get; private set; } = string.Empty;

    public string ConnectionDirectory { get; private set; } = string.Empty;

    public ConnectResult Connect(IFileSystem fileSystem, string absolutePathToWorkingDirectory)
    {
        if (FileSystem is not null)
        {
            return new ConnectResult.NotSupportedOperation();
        }

        if (!fileSystem.DirectoryExists(absolutePathToWorkingDirectory))
        {
            return new ConnectResult.Failure($"Directory {absolutePathToWorkingDirectory} doesn't exist");
        }

        FileSystem = fileSystem;
        WorkingDirectory = absolutePathToWorkingDirectory;
        ConnectionDirectory = absolutePathToWorkingDirectory;
        return new ConnectResult.Success();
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