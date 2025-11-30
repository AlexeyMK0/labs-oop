using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public interface IFileSystemBuilder
{
    IFileSystemState Build(FileSystemCore core);

    IFileSystemBuilder WithPath(string path);
}