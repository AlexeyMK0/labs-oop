namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.ParseCommandResultEntities.FailureReasons;

public class UnexpectedCommandEnd : IParseCommandResultFailureReason
{
    public override string ToString()
    {
        return "Unexpected Command End";
    }
}