using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

public class ConnectedToLocalFileSystemState : IFileSystemState
{
    private readonly IPathResolver _resolver;

    public IDirectory WorkingDirectory { get; private set; }

    public ConnectedToLocalFileSystemState(IDirectory workingDirectory, IPathResolver resolver)
    {
        WorkingDirectory = workingDirectory;
        _resolver = resolver;
    }

    public bool Connect(IFileSystemBuilder builder, FileSystemCore core)
    {
        return false;
    }

    public bool Disconnect(FileSystemCore core)
    {
        core.UpdateState(new FileSystemDisconnectedState());
        return true;
    }

    // TODO: add result type
    // TODO: maybe add responsibility chain
    public FindFileResult FindFile(string path)
    {
        if (!_resolver.IsRooted(path))
        {
            path = _resolver.MakePathAbsolute(path, WorkingDirectory);
        }

        return File.Exists(path)
            ? new FindFileResult.Success(LocalFileSystemFile.FromAbsolutePath(path))
            : new FindFileResult.FileNotFound();
    }

    public FindDirectoryResult FindDirectory(string path)
    {
        if (!_resolver.IsRooted(path))
        {
            path = _resolver.MakePathAbsolute(path, WorkingDirectory);
        }

        return Directory.Exists(path)
            ? new FindDirectoryResult.Success(LocalFileSystemDirectory.FromAbsolutePath(path))
            : new FindDirectoryResult.DirectoryNotFound();
    }

    public bool ChangeDirectory(IDirectory newDirectory, FileSystemCore core)
    {
        WorkingDirectory = newDirectory;
        return true;
    }

    public bool TreeList(int depth, FileSystemCore core)
    {
        throw new NotImplementedException();
    }

    public bool MoveFile(IFile moveTarget, IDirectory destinationFolder, FileSystemCore core)
    {
        File.Move(
            moveTarget.AbsolutePath,
            _resolver.MakePathAbsolute(moveTarget.Name, destinationFolder));
        return true;
    }

    public bool CopyFile(IFile copyTarget, IDirectory destinationFolder, FileSystemCore core)
    {
        File.Copy(
            copyTarget.AbsolutePath,
            _resolver.MakePathAbsolute(copyTarget.Name, destinationFolder));
        return true;
    }

    public bool DeleteFile(IFile deleteTarget, FileSystemCore core)
    {
        File.Delete(deleteTarget.AbsolutePath);
        return true;
    }

    public bool RenameFile(IFile renameTarget, string newFileName, FileSystemCore core)
    {
        newFileName = _resolver.PathToRenamedFile(newFileName, renameTarget);
        File.Move(renameTarget.AbsolutePath, newFileName);
        return true;
    }

    /*public bool ChangeDirectory(IDirectory newDirectory, FileSystemCore core)
    {
        WorkingDirectory = newDirectory;
        return true;
    }

    public bool TreeList(int depth, FileSystemCore core)
    {
        throw new NotImplementedException();
    }

    public bool MoveFile(IFile file, IDirectory directory, FileSystemCore core)
    {
        file = AddWorkingRootIfNotRooted(file);
        if (!CanCopyOrMove(file, directory))
        {
            return false;
        }

        File.Move(file, Path.Combine(directory, Path.GetFileName(file)));
        return true;
    }

    public bool CopyFile(IFile file, IDirectory directory, FileSystemCore core)
    {
        file = AddWorkingRootIfNotRooted(file);
        if (!CanCopyOrMove(file, directory))
        {
            return false;
        }


        File.Copy(file, Path.Combine(directory, Path.GetFileName(file)));
        return true;
    }

    public bool DeleteFile(string fullPathToFile, FileSystemCore core)
    {
        fullPathToFile = AddWorkingRootIfNotRooted(fullPathToFile);
        if (!File.Exists(fullPathToFile))
        {
            return false;
        }

        File.Delete(fullPathToFile);
        return true;
    }

    // Wrap path resolver in Decorator
    public bool RenameFile(IFile renameTarget, string newFileName, FileSystemCore core)
    {
        renameTarget = AddWorkingRootIfNotRooted(renameTarget);
        string parentName = Path.GetDirectoryName(renameTarget)
                            ?? Path.GetPathRoot(renameTarget)
                            ?? throw new InvalidOperationException();

        if (!CanCopyOrMove(renameTarget, parentName))
        {
            return false;
        }

        newFileName = AddRootIfNotRooted(
            newFileName,
            parentName);

        File.Move(renameTarget, newFileName);
        return true;
    }

    private static bool CanCopyOrMove(IFile sourceFile, IDirectory destinationFolder)
    {
        return File.Exists(sourceFile.AbsolutePath) && Directory.Exists(destinationFolder.AbsolutePath);
    }
    */
}