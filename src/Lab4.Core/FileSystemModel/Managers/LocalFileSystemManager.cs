using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Drivers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;

public class LocalFileSystemManager : IFileSystemManager
{
    private readonly LocalFileSystemDriver _driver;

    private readonly LocalFileSystemPathResolver _resolver;

    private IDirectory? _directory;

    private IDirectory? _connectionDirectory;

    public LocalFileSystemManager(string absolutePathToWorkingDirectory)
    {
        _driver = new LocalFileSystemDriver();
        _resolver = new LocalFileSystemPathResolver();
        if (!TryConnectTo(absolutePathToWorkingDirectory))
        {
            throw new DirectoryNotFoundException(absolutePathToWorkingDirectory);
        }
    }

    public LocalFileSystemManager()
    {
        _driver = new LocalFileSystemDriver();
        _resolver = new LocalFileSystemPathResolver();
    }

    public IDirectory WorkingDirectory =>
        _directory ?? throw new InvalidOperationException("FileSystem is not connected");

    public IDirectory ConnectionDirectory =>
        _connectionDirectory ?? throw new InvalidOperationException("FileSystem is not connected");

    public bool IsConnected => _directory is not null;

    public bool TryConnectTo(string absolutePathToWorkingDirectory)
    {
        if (!_driver.DirectoryExists(absolutePathToWorkingDirectory))
        {
            return false;
        }

        _connectionDirectory = LocalFileSystemDirectory.FromAbsolutePath(absolutePathToWorkingDirectory);
        _directory = LocalFileSystemDirectory.FromAbsolutePath(absolutePathToWorkingDirectory);
        return true;
    }

    public bool IsPureFileName(string name)
    {
        return _driver.FindParent(name) is null;
    }

    public IFile? FindFile(string path)
    {
        path = _resolver.NormalizePath(path, WorkingDirectory);
        return _driver.FileExists(path) && _driver.IsReachableFromDirectory(path, ConnectionDirectory.AbsolutePath)
            ? LocalFileSystemFile.FromAbsolutePath(path)
            : null;
    }

    public IDirectory? FindDirectory(string path)
    {
        path = _resolver.NormalizePath(path, WorkingDirectory);
        return _driver.DirectoryExists(path) && _driver.IsReachableFromDirectory(path, ConnectionDirectory.AbsolutePath)
            ? LocalFileSystemDirectory.FromAbsolutePath(path)
            : null;
    }

    public bool ContainsEntity(IDirectory directory, string relativePath)
    {
        return Path.Exists(_resolver.NormalizePath(relativePath, directory));
    }

    public IDirectory? FindParent(IFileSystemEntry entry)
    {
        string parentPath = _driver.FindParent(entry.AbsolutePath)
                            ?? throw new InvalidOperationException($"Entry of {entry} is invalid");
        return FindDirectory(parentPath);
    }

    public Stream OpenFileForRead(IFile fileToOpen)
    {
        return _driver.OpenFileForRead(fileToOpen.AbsolutePath);
    }

    public void ChangeDirectory(IDirectory newDirectory)
    {
        _directory = newDirectory;
    }

    public void MoveFile(IFile moveTarget, IDirectory destinationFolder)
    {
        _driver.MoveFile(
            moveTarget.AbsolutePath,
            _resolver.NormalizePath(moveTarget.Name, destinationFolder));
    }

    public void CopyFile(IFile copyTarget, IDirectory destinationFolder)
    {
        _driver.CopyFile(
            copyTarget.AbsolutePath,
            _resolver.NormalizePath(copyTarget.Name, destinationFolder));
    }

    public void DeleteFile(IFile deleteTarget)
    {
        _driver.DeleteFile(deleteTarget.AbsolutePath);
    }

    public void RenameFile(IFile renameTarget, string newFileName)
    {
        newFileName = _resolver.PathToRenamedFile(newFileName, renameTarget);
        _driver.RenameFile(renameTarget.AbsolutePath, newFileName);
    }
}