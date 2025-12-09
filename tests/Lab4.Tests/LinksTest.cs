using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.TestHelpers;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests;

public class LinksTest
{
    private static readonly string[] CorrectCommands =
    [
        "connect dir -m local",
        "disconnect",
        "tree goto dir",
        "tree list -d 123",
        "file show f1 -m console",
        "file move f1 dir",
        "file copy f1 dir",
        "file rename f1 f2",
        "file delete f1",
    ];

    // [0] is command, others are args
    private static readonly string[][] CommandsWithRequiredArguments =
    [
        ["connect", "dir"],
        ["tree goto", "dir"],
        ["tree list", "-d 123"],
        ["file show", "f1", "-m console"],
        ["file move", "f1", "dir"],
        ["file copy", "f1", "dir"],
        ["file rename", "f1", "f2"],
        ["file delete", "f1"],
    ];

    private static readonly string[] CommandsWithWrongTypesOfArguments =
    [
        "tree list -d not_a_number",
        "file show f1 -m wrong_argument_value",
    ];

    private static readonly string[] ExtraArgs =
    [
        "extra1",
        "extra2",
        "multiple extra args",
        "Ras;dkjfa;Asdf;jf;aN;dfjk;D;jf;anausiuerq[Osjf;nvalmM",
        "(),[] .   !@#$%^&*(_)(*&^%œ∑´®†¥¨ˆøπ“‘åß∂ƒ©˙∆˚¬…æ≈ç√∫˜µ≤≥µºª•¶§∞¢£™¡?/`~",
        "русские буковки дым ъыъ эюя ъъъбютимсчябю/йъцзущкгеопываы/юбььььжжжэ",
    ];

    private static readonly string[] InvalidCommands =
    [
        "i_am_invalid",
        "tree invalidus",
        "file wrong_command",
    ];

    private static readonly string[] CommandWithUnexpectedEnd =
    [
        "tree",
        "file",
        "      ",
    ];

    [Fact]
    public void DefaultParser_CorrectCommandsPassedToParser_Success()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string correctCommand in CorrectCommands)
        {
            ParseCommandResult result = parser.ParseCommand(correctCommand);
            Assert.IsType<ParseCommandResult.Success>(result);
        }
    }

    [Fact]
    public void DefaultParser_CommandsWithExtraArgumentsPassed_Success()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string correctCommand in CorrectCommands)
        {
            foreach (string arg in ExtraArgs)
            {
                string newCommand = correctCommand + " " + arg;
                ParseCommandResult result = parser.ParseCommand(newCommand);
                Assert.IsType<ParseCommandResult.Success>(result);
            }
        }
    }

    [Fact]
    public void DefaultParser_CommandsWithLackOfArgumentsPassed_Failure()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string[] commandAndArgs in CommandsWithRequiredArguments)
        {
            string command = string.Empty;
            for (int i = 0; i < commandAndArgs.Length - 1; i++)
            {
                command += commandAndArgs[i] + " ";
                ParseCommandResult.Failure failure =
                    Assert.IsType<ParseCommandResult.Failure>(parser.ParseCommand(command));
                Assert.IsType<MissingCommandArgumentsFailure>(failure.Reason);
            }
        }
    }

    [Fact]
    public void DefaultParser_ArgsOfWrongType_Failure()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string command in CommandsWithWrongTypesOfArguments)
        {
            Assert.IsType<ParseCommandResult.Failure>(parser.ParseCommand(command));
        }
    }

    [Fact]
    public void DefaultParser_InvalidCommand_Failure()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string command in InvalidCommands)
        {
            ParseCommandResult.Failure
                failure = Assert.IsType<ParseCommandResult.Failure>(parser.ParseCommand(command));
            Assert.IsType<InvalidCommand>(failure.Reason);
        }
    }

    [Fact]
    public void DefaultParser_UnexpectedEndCommand_Failure()
    {
        Parser parser = new DefaultParserFactory().Create();

        foreach (string command in CommandWithUnexpectedEnd)
        {
            ParseCommandResult.Failure
                failure = Assert.IsType<ParseCommandResult.Failure>(parser.ParseCommand(command));
            Assert.IsType<UnexpectedCommandEnd>(failure.Reason);
        }
    }
}