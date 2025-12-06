namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Drivers;

public interface IFileSystemDriver
{
    bool FileExists(string path);

    bool DirectoryExists(string path);

    void MoveFile(string moveTarget, string movedFilePath);

    void CopyFile(string filePath, string copiedFilePath);

    void DeleteFile(string deleteTarget);

    void RenameFile(string renameTarget, string newAbsoluteFileName);
}