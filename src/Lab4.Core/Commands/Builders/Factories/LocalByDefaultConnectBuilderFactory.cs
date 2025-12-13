using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;

public class LocalByDefaultConnectBuilderFactory : ICommandBuilderFactory<ConnectCommandBuilder>
{
    public ConnectCommandBuilder Create()
    {
        var builder = new ConnectCommandBuilder();
        builder.WithFileSystem(new LocalFileSystem());
        return builder;
    }
}