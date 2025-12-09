using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;

public class LocalFileSystemPathResolver : IPathResolver
{
    public bool IsRooted(string path)
    {
        return Path.IsPathRooted(path);
    }

    public string AssurePathIsAbsolute(string path, IDirectory whereToPut)
    {
        return IsRooted(path) ? path : Path.Combine(whereToPut.AbsolutePath, path);
    }

    public string NormalizePath(string path, IDirectory whereToPut)
    {
        return Path.GetFullPath(AssurePathIsAbsolute(path, whereToPut));
    }

    public string PathToRenamedFile(string fileName, IFile whereToPut)
    {
        string parentName = Path.GetDirectoryName(whereToPut.AbsolutePath)
                            ?? Path.GetPathRoot(whereToPut.AbsolutePath)
                            ?? throw new InvalidOperationException(
                                $"couldn't get parent name of {whereToPut.AbsolutePath}");
        return Path.Combine(parentName, fileName);
    }
}