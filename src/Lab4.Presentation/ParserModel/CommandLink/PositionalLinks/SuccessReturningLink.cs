using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public sealed class SuccessReturningLink<T> : IPositionalArgumentParserLink<T>
    where T : ICommandBuilder
{
    public PositionalArgumentsProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        return new PositionalArgumentsProcessingResult.Success(true);
    }

    public IPositionalArgumentParserLink<T> AddNext(IPositionalArgumentParserLink<T> link)
    {
        throw new NotSupportedException("Cannot addNext to terminal link");
    }
}