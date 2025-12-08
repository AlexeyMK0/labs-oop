using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public abstract class FlagParserLinkBase<T> : IFlagParserLink<T>
    where T : ICommandBuilder
{
    private readonly string _flagValue;

    private IFlagParserLink<T>? _next;

    protected FlagParserLinkBase(string flagValue)
    {
        _flagValue = flagValue;
    }

    public FlagProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        if (tokenEnumerator.Current.Value != _flagValue)
            return CallNext(commandBuilder, tokenEnumerator);

        if (!tokenEnumerator.MoveNext())
            return new FlagProcessingResult.Failure($"Flag {_flagValue} requires an argument");

        FlagProcessingResult result = ParseValue(commandBuilder, tokenEnumerator);
        return result;
    }

    public IFlagParserLink<T> AddNext(IFlagParserLink<T> link)
    {
        if (_next is null)
        {
            _next = link;
        }
        else
        {
            _next.AddNext(link);
        }

        return this;
    }

    protected abstract FlagProcessingResult ParseValue(T commandBuilder, IEnumerator<Token> tokenEnumerator);

    private FlagProcessingResult CallNext(
        T commandBuilder,
        IEnumerator<Token> tokenEnumerator)
    {
        if (_next is null)
            return new FlagProcessingResult.NothingFound(true);

        return _next.Execute(commandBuilder, tokenEnumerator);
    }
}