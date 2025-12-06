using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Drivers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;

public class LocalFileSystemManager : IFileSystemManager
{
    private readonly LocalFileSystemDriver _driver;

    private readonly LocalFileSystemPathResolver _resolver;

    public LocalFileSystemManager(string absolutePathToWorkingDirectory)
    {
        _driver = new LocalFileSystemDriver();
        _resolver = new LocalFileSystemPathResolver();
        if (!_driver.DirectoryExists(absolutePathToWorkingDirectory))
        {
            // TODO: create a better exception
            throw new DirectoryNotFoundException(absolutePathToWorkingDirectory);
        }

        WorkingDirectory = LocalFileSystemDirectory.FromAbsolutePath(absolutePathToWorkingDirectory);
    }

    public IDirectory WorkingDirectory { get; private set; }

    public IFile? FindFile(string path)
    {
        path = _resolver.AssurePathIsAbsolute(path, WorkingDirectory);
        return _driver.FileExists(path) ? LocalFileSystemFile.FromAbsolutePath(path) : null;
    }

    public IDirectory? FindDirectory(string path)
    {
        path = _resolver.AssurePathIsAbsolute(path, WorkingDirectory);
        return _driver.DirectoryExists(path) ? LocalFileSystemDirectory.FromAbsolutePath(path) : null;
    }

    // TODO: maybe check if directory is of correct type
    public void ChangeDirectory(IDirectory newDirectory)
    {
        WorkingDirectory = newDirectory;
    }

    public void MoveFile(IFile moveTarget, IDirectory destinationFolder)
    {
        _driver.MoveFile(
            moveTarget.AbsolutePath,
            _resolver.AssurePathIsAbsolute(moveTarget.Name, destinationFolder));
    }

    public void CopyFile(IFile copyTarget, IDirectory destinationFolder)
    {
        _driver.CopyFile(
            copyTarget.AbsolutePath,
            _resolver.AssurePathIsAbsolute(copyTarget.Name, destinationFolder));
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