namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public interface ISelectorLink<T>
{
    ISelectorLink<T> AddNext(ISelectorLink<T> link);

    T? TrySelect(string mode);
}