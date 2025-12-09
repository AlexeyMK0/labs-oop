using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.States;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.CommandNodeLinks;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.NodeFactories;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main(string[] args)
    {
        var core = new FileSystemCore(new FileSystemDisconnectedState());
        INextCommandParserLink availableCommands =
            new ParseNodeIfCanEatLink(new FileNodeFactory().Create())
                .AddNext(new ParseNodeIfCanEatLink(new ConnectNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new DisconnectNodeFactory().Create()))
                .AddNext(new ParseNodeIfCanEatLink(new TreeParserNodeFactory().Create()));

        Parser parser = new(new SplitTokenizer(), availableCommands);
        while (true)
        {
            string line = Console.ReadLine() ?? string.Empty;
            if (ProcessCommand(line, parser, core))
            {
                break;
            }
        }
    }

    private static bool ProcessCommand(string line, Parser parser, FileSystemCore core)
    {
        if (line.Trim() == "exit")
            return true;

        ParseCommandResult commandResult = parser.ParseCommand(line);
        ProcessCommandParseResult(commandResult, core);
        return false;
    }

    private static void ProcessCommandParseResult(ParseCommandResult parseCommandResult, FileSystemCore core)
    {
        switch (parseCommandResult)
        {
            case ParseCommandResult.Success successResult:
                ExecuteCommand(successResult.Command, core);
                break;
            case ParseCommandResult.Failure failureResult:
                Console.WriteLine("Failure: " + failureResult.Reason);
                break;
        }
    }

    private static void ExecuteCommand(ICommand command, FileSystemCore core)
    {
        CommandResult result = command.Execute(core);
        switch (result)
        {
            case CommandResult.Failure failure:
                Console.WriteLine("Failed: " + failure.Reason);
                break;
            case CommandResult.Success success:
                Console.WriteLine("Success");
                break;
        }
    }
}