using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Managers;

public interface IFileSystemManager
{
    IDirectory WorkingDirectory { get; }

    IFile? FindFile(string path);

    IDirectory? FindDirectory(string path);

    void ChangeDirectory(IDirectory newDirectory);

    void MoveFile(IFile moveTarget, IDirectory destinationFolder);

    void CopyFile(IFile copyTarget, IDirectory destinationFolder);

    void DeleteFile(IFile deleteTarget);

    void RenameFile(IFile renameTarget, string newFileName);
}