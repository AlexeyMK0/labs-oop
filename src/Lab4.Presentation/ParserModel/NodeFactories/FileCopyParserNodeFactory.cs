using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class FileCopyParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        IPositionalArgumentParserLink<FileCopyCommandBuilder> link
            = new SourceArgumentParseLink<FileCopyCommandBuilder>()
                .AddNext(new DestArgumentParserLink<FileCopyCommandBuilder>());

        return new FileCopyParserNode("copy", link);
    }
}