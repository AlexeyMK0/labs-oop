using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class FileMoveParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        IPositionalArgumentParserLink<FileMoveCommandBuilder> link
            = new SourceArgumentParseLink<FileMoveCommandBuilder>()
                .AddNext(new DestArgumentParserLink<FileMoveCommandBuilder>());
        return new FileMoveCommandParserNode("move", link);
    }
}