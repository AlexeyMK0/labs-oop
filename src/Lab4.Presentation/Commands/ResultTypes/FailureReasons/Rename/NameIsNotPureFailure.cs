namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.ResultTypes.FailureReasons.Rename;

public class NameIsNotPureFailure : ICommandFailureReason
{
    private readonly string _name;

    public NameIsNotPureFailure(string name)
    {
        _name = name;
    }

    public override string ToString()
    {
        return $"File name: {_name} is not pure (i.e has parent or rooted)";
    }
}