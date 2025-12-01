using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.Files;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

public interface IFileWriter
{
    void WriteFile(IFile file);
}