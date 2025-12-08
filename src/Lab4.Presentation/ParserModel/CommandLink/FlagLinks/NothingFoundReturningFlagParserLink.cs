using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public class NothingFoundReturningFlagParserLink<T> : IFlagParserLink<T>
    where T : ICommandBuilder
{
    public FlagProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        return new FlagProcessingResult.NothingFound(true);
    }

    public IFlagParserLink<T> AddNext(IFlagParserLink<T> link)
    {
        throw new InvalidOperationException();
    }
}