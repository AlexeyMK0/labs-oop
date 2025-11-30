using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public interface IFileSystemState
{
    IDirectory? WorkingDirectory { get; }

    FindFileResult FindFile(string path);

    FindDirectoryResult FindDirectory(string path);

    bool Connect(IFileSystemBuilder builder, FileSystemCore core);

    bool Disconnect(FileSystemCore core);

    bool ChangeDirectory(IDirectory newDirectory, FileSystemCore core);

    bool TreeList(int depth, FileSystemCore core);

    bool MoveFile(IFile moveTarget, IDirectory destinationFolder, FileSystemCore core);

    bool CopyFile(IFile copyTarget, IDirectory destinationFolder, FileSystemCore core);

    bool DeleteFile(IFile deleteTarget, FileSystemCore core);

    bool RenameFile(IFile renameTarget, string newFileName, FileSystemCore core);
}