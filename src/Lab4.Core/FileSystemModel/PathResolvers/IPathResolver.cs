using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.PathResolvers;

public interface IPathResolver
{
    bool IsRooted(string path);

    string AssurePathIsAbsolute(string path, IDirectory whereToPut);

    string NormalizePath(string path, IDirectory whereToPut);

    string PathToRenamedFile(string fileName, IFile whereToPut);
}