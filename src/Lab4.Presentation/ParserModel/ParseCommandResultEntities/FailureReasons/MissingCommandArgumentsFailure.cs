namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

public class MissingCommandArgumentsFailure : IParseCommandResultFailureReason
{
    private readonly IEnumerable<string> _missingCommands;

    public MissingCommandArgumentsFailure(IEnumerable<string> missingCommands)
    {
        _missingCommands = missingCommands;
    }

    public override string ToString()
    {
        return "Missing command arguments: " + string.Join(", ", _missingCommands);
    }
}