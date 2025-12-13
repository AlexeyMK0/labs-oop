using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class FileNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        return new FileCommandParserNode(
            new FileMoveParserNodeFactory().Create()
                .AddNext(new FileDeleteParserNodeFactory().Create())
                .AddNext(new FileCopyParserNodeFactory().Create())
                .AddNext(new FileShowParserNodeFactory().Create())
                .AddNext(new FileRenameParserNodeFactory().Create()),
            "file");
    }
}