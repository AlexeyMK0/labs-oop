using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

public class LocalFileSystem : IFileSystem
{
    public bool DirectoryExists(string absolutePathToDirectory)
    {
        return Directory.Exists(absolutePathToDirectory);
    }

    public bool FileExists(string absolutePathToFile)
    {
        return File.Exists(absolutePathToFile);
    }

    public bool EntityExistsInDirectory(string pathToEntity, string pathToDirectory)
    {
        return pathToEntity.StartsWith(pathToDirectory);
    }

    public string AssurePathIsFull(string pathToFile, string relativePathToRoot)
    {
        return Path.GetFullPath(pathToFile, relativePathToRoot);
    }

    public string GetFileName(string pathToFile)
    {
        return Path.GetFileName(pathToFile);
    }

    public string? GetParentName(string pathToEntity)
    {
        string? parent = Path.GetDirectoryName(pathToEntity);
        return string.IsNullOrEmpty(parent) ? null : parent;
    }

    public IDirectory? FindDirectory(string absolutePathToDirectory)
    {
        return LocalFileSystemDirectory.FromAbsolutePath(absolutePathToDirectory);
    }

    public void CopyFile(string sourcePathToFile, string newPathToFile)
    {
        File.Copy(sourcePathToFile, newPathToFile);
    }

    public void DeleteFile(string deleteTarget)
    {
        File.Delete(deleteTarget);
    }

    public void RenameFile(string sourcePathToFile, string newPathToFile)
    {
        File.Move(sourcePathToFile, newPathToFile);
    }

    public void MoveFile(string sourcePathToFile, string newPathToFile)
    {
        File.Move(sourcePathToFile, newPathToFile);
    }

    public Stream OpenFileForRead(string absolutePathToFile)
    {
        return File.Open(absolutePathToFile, FileMode.Open, FileAccess.Read, FileShare.Read);
    }
}