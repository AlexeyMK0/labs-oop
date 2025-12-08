namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.CommonReasons;

public class DirectoryNotFoundFailure : ICommandFailureReason
{
    private readonly string _whereToGo;

    public DirectoryNotFoundFailure(string whereToGo)
    {
        _whereToGo = whereToGo;
    }

    public override string ToString()
    {
        return $"Directory {_whereToGo} not found or unavailable";
    }
}