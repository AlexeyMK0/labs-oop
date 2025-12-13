using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.TestHelpers;

public class DefaultParserFactory
{
    public Parser Create()
    {
        ICommandParserNode availableCommands =
            new FileNodeFactory().Create()
                .AddNext(new ConnectNodeFactory().Create())
                .AddNext(new DisconnectNodeFactory().Create())
                .AddNext(new TreeParserNodeFactory().Create());

        return new Parser(new SplitTokenizer(), availableCommands);
    }
}