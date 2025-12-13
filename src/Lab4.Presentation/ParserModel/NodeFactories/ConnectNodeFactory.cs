using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class ConnectNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        IPositionalArgumentParserLink<ConnectCommandBuilder> link
            = new SourceArgumentParseLink<ConnectCommandBuilder>();
        IFlagParserLink<ConnectCommandBuilder> flagLinks
            = new ConnectModeFlagParserLink<ConnectCommandBuilder>(new OnlyLocalFileSystemBuilderSelectorLink(), "-m");
        return new ConnectParserNode("connect", link, flagLinks, new LocalByDefaultConnectBuilderFactory());
    }
}