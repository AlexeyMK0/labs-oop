using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Factories;

public interface IConnectCommandBuilderFactory
{
    ConnectCommandBuilder Create();
}