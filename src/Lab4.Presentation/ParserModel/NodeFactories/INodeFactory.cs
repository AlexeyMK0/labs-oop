using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;

public interface INodeFactory
{
    ICommandParserNode Create();
}