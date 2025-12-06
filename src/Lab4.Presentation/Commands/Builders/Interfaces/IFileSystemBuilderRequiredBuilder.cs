using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;

public interface IFileSystemBuilderRequiredBuilder : ICommandBuilder
{
    IFileSystemBuilderRequiredBuilder WithFileSystemBuilder(IFileSystemBuilder fileSystemBuilder);
}