using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public interface IPositionalArgumentParserLink<T> where T : ICommandBuilder
{
    PositionalArgumentsProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator);

    IPositionalArgumentParserLink<T> AddNext(IPositionalArgumentParserLink<T> link);
}