using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.TreeNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class TreeParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        INextCommandParserLink children =
            new ParseNodeIfCanEatLink(new TreeGotoParserNodeFactory().Create())
                .AddNext(new ParseNodeIfCanEatLink(new TreeListParserNodeFactory().Create()));

        return new TreeCommandParserNode(children, "tree");
    }
}