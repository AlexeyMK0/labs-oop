using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandNodes;

public class BuildResultToParseCommandParseResultConverter
{
    public ParseCommandResult Process(BuildResult buildResult)
    {
        return buildResult switch
        {
            BuildResult.Success buildSuccess => new ParseCommandResult.Success(buildSuccess.Command),
            BuildResult.Failure buildFailure => new ParseCommandResult.Failure(
                new MissingCommandArgumentsFailure(buildFailure.MissingArguments)),
            _ => throw new InvalidOperationException("Unknown build result"),
        };
    }
}