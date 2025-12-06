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
}