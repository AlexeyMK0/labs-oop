using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Factories;

public class LocalByDefaultConnectBuilderFactory : IConnectCommandBuilderFactory
{
    public ConnectCommandBuilder Create()
    {
        var builder = new ConnectCommandBuilder();
        builder.WithFileSystemBuilder(new LocalFileSystemBuilder());
        return builder;
    }
}