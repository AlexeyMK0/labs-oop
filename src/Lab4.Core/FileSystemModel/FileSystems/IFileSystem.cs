using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

public interface IFileSystem
{
    bool DirectoryExists(string absolutePathToDirectory);

    bool FileExists(string absolutePathToFile);

    bool EntityExistsInDirectory(string pathToEntity, string pathToDirectory);

    string AssurePathIsFull(string pathToFile, string relativePathToRoot);

    string GetFileName(string pathToFile);

    string? GetParentName(string pathToEntity);

    IDirectory? FindDirectory(string absolutePathToDirectory);

    void CopyFile(string sourcePathToFile, string newPathToFile);

    void DeleteFile(string deleteTarget);

    void RenameFile(string sourcePathToFile, string newPathToFile);

    void MoveFile(string sourcePathToFile, string newPathToFile);

    Stream OpenFileForRead(string absolutePathToFile);
}