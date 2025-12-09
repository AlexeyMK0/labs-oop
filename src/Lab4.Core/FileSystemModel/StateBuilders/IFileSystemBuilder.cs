namespace Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

public interface IFileSystemBuilder
{
    StateBuildResult Build(FileSystemCore core);

    IFileSystemBuilder WithPath(string path);
}