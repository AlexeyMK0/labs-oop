using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Factories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class TreeListParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        var positionals = new SuccessReturningLink<TreeListCommandBuilder>();

        IFlagParserLink<TreeListCommandBuilder> flags
            = new DepthParserLink<TreeListCommandBuilder>("-d");

        return new TreeListCommandParserNode(
            "list",
            positionals,
            flags,
            new ConsoleByDefaultTreeListCommandBuilderFactory());
    }
}