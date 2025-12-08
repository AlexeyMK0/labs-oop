using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class DisconnectNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        return new DisconnectCommandParserNode("disconnect");
    }
}