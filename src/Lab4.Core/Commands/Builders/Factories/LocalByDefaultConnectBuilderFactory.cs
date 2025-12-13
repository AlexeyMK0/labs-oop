using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Factories;

public class LocalByDefaultConnectBuilderFactory : ICommandBuilderFactory<ConnectCommandBuilder>
{
    public ConnectCommandBuilder Create()
    {
        var builder = new ConnectCommandBuilder();
        builder.WithFileSystemBuilder(new LocalFileSystemBuilder());
        return builder;
    }
}