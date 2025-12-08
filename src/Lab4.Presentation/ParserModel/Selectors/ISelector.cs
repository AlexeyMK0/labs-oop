namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public interface ISelector<out T>
{
    T? TrySelect(string mode);
}