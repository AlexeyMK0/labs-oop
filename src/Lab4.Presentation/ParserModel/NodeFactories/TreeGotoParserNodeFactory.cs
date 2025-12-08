using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class TreeGotoParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        IPositionalArgumentParserLink<TreeGotoCommandBuilder> positionals =
            new DestArgumentParserLink<TreeGotoCommandBuilder>();

        return new GotoCommandParserNode("goto", positionals);
    }
}