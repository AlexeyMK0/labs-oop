using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Directories;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;

public interface IFileSystemEntryVisitor
{
    void Accept(IFile file);

    void Accept(IDirectory directory);
}