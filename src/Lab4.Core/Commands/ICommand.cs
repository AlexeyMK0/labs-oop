using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands;

public interface ICommand
{
    CommandResult Execute(FileSystemCore fileSystemCore);
}