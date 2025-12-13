namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public abstract class SelectorLinkBase<T> : ISelectorLink<T>
{
    private ISelectorLink<T>? _next;

    public ISelectorLink<T> AddNext(ISelectorLink<T> link)
    {
        if (_next == null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return this;
    }

    public abstract T? TrySelect(string mode);

    protected T? CallNext(string mode)
    {
        if (_next is null)
        {
            return default;
        }

        return _next.TrySelect(mode);
    }
}