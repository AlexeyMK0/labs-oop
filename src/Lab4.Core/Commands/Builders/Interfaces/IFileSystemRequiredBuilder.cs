using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;

public interface IFileSystemRequiredBuilder : ICommandBuilder
{
    IFileSystemRequiredBuilder WithFileSystem(IFileSystem fileSystem);
}