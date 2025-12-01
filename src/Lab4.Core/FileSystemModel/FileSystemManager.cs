using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.OperationResults;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

// Decompose on Commands
public class FileSystemManager
{
    private readonly FileSystemCore _fileSystemCore;

    public FileSystemManager()
    {
        _fileSystemCore = new FileSystemCore(new FileSystemDisconnectedState());
    }

    public bool TryConnect(string address, IFileSystemBuilder builder)
    {
        builder.WithPath(address);
        return _fileSystemCore.State.Connect(builder, _fileSystemCore);
    }

    public bool TryDisconnect()
    {
        return _fileSystemCore.State.Disconnect(_fileSystemCore);
    }

    public bool TryMoveFile(string sourceFileName, string destinationFolder)
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(sourceFileName, _fileSystemCore);
        FindDirectoryResult directoryFindResult = _fileSystemCore.State.FindDirectory(destinationFolder, _fileSystemCore);
        if (fileFindResult is not FindFileResult.Success foundFile
            || directoryFindResult is not FindDirectoryResult.Success foundDirectory)
        {
            return false;
        }

        return _fileSystemCore.State.MoveFile(foundFile.File, foundDirectory.Directory, _fileSystemCore);
    }

    public bool TryCopyFile(string sourceFileName, string destinationFolder)
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(sourceFileName, _fileSystemCore);
        FindDirectoryResult directoryFindResult = _fileSystemCore.State.FindDirectory(destinationFolder, _fileSystemCore);
        if (fileFindResult is not FindFileResult.Success foundFile
            || directoryFindResult is not FindDirectoryResult.Success foundDirectory)
        {
            return false;
        }

        return _fileSystemCore.State.CopyFile(foundFile.File, foundDirectory.Directory, _fileSystemCore);
    }

    public bool TryDeleteFile(string deleteTarget)
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(deleteTarget, _fileSystemCore);
        if (fileFindResult is not FindFileResult.Success foundFile)
        {
            return false;
        }

        return _fileSystemCore.State.DeleteFile(foundFile.File, _fileSystemCore);
    }

    public RenameResult TryRenameFile(string pathToFile, string newFileName)
    {
        FindFileResult fileFindResult = _fileSystemCore.State.FindFile(pathToFile, _fileSystemCore);
        if (fileFindResult is not FindFileResult.Success foundFile)
        {
            return new RenameResult.FileNotFound();
        }

        bool result = _fileSystemCore.State.RenameFile(foundFile.File, newFileName, _fileSystemCore);
        return result ? new RenameResult.Success() : new RenameResult.ProcessingError("Processing error");
    }
}