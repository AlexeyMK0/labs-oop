namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Drivers;

public class LocalFileSystemDriver : IFileSystemDriver
{
    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    public bool Exists(string path)
    {
        return Path.Exists(path);
    }

    public bool IsReachableFromDirectory(string absolutePathToEntity, string absolutePathToDirectory)
    {
        return absolutePathToEntity.StartsWith(absolutePathToDirectory);
    }

    public void MoveFile(string moveTarget, string movedFilePath)
    {
        File.Move(moveTarget, movedFilePath);
    }

    public void CopyFile(string filePath, string copiedFilePath)
    {
        File.Copy(filePath, copiedFilePath);
    }

    public void DeleteFile(string deleteTarget)
    {
        File.Delete(deleteTarget);
    }

    public void RenameFile(string renameTarget, string newAbsoluteFileName)
    {
        File.Move(renameTarget, newAbsoluteFileName);
    }

    public string? FindParent(string path)
    {
        string? parent = Path.GetDirectoryName(path);
        return string.IsNullOrEmpty(parent) ? null : parent;
    }

    public Stream OpenFileForRead(string path)
    {
        return File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
    }
}