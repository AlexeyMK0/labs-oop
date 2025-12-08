using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public interface IFlagParserLink<T>
    where T : ICommandBuilder
{
    IFlagParserLink<T> AddNext(IFlagParserLink<T> link);

    FlagProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator);
}