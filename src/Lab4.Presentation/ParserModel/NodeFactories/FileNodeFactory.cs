using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class FileNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        return new FileCommandParserNode(
            new ParseNodeIfCanEatLink(new FileMoveParserNodeFactory().Create())
                .AddNext(new ParseNodeIfCanEatLink(new FileDeleteParserNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new FileCopyParserNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new FileShowParserNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new FileRenameParserNodeFactory().Create())));
    }
}