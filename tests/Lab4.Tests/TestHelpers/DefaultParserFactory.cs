using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.TestHelpers;

public class DefaultParserFactory
{
    public Parser Create()
    {
        INextCommandParserLink availableCommands =
            new ParseNodeIfCanEatLink(new FileNodeFactory().Create())
                .AddNext(new ParseNodeIfCanEatLink(new ConnectNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new DisconnectNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new TreeParserNodeFactory().Create()));

        return new Parser(new SplitTokenizer(), availableCommands);
    }
}