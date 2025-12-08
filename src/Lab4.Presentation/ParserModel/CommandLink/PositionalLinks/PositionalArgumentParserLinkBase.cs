using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public abstract class PositionalArgumentParserLinkBase<T> : IPositionalArgumentParserLink<T> where T : ICommandBuilder
{
    private IPositionalArgumentParserLink<T>? _next;

    public abstract CommandBuilderProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator);

    public IPositionalArgumentParserLink<T> AddNext(IPositionalArgumentParserLink<T> link)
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

    protected CommandBuilderProcessingResult CallNext(
        T commandBuilder,
        IEnumerator<Token> tokenEnumerator)
    {
        bool hasNext = tokenEnumerator.MoveNext();
        if (_next is null)
            return new CommandBuilderProcessingResult.Success(hasNext);

        if (!hasNext)
        {
            return new CommandBuilderProcessingResult.Failure(
                "Too little arguments number");
        }

        return _next.Execute(commandBuilder, tokenEnumerator);
    }
}