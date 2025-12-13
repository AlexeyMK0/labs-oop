using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Implementations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes.Nodes.FileNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public class FileShowParserNodeFactory : INodeFactory
{
    public ICommandParserNode Create()
    {
        IPositionalArgumentParserLink<FileShowCommandBuilder> posititonals =
            new SourceArgumentParseLink<FileShowCommandBuilder>();
        IFlagParserLink<FileShowCommandBuilder> flags
            = new ShowModeFlagParserLink<FileShowCommandBuilder>("-m", new OnlyConsoleFileWriterSelectorLink());

        return new FileShowCommandParserNode("show", posititonals, flags);
    }
}