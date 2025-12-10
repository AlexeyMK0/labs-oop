using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public class DestArgumentParserLink<T> : PositionalArgumentParserLinkBase<T>
    where T : IDestPathRequiredCommandBuilder
{
    public override PositionalArgumentsProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        commandBuilder.WithDest(tokenEnumerator.Current.Value);
        return CallNext(commandBuilder, tokenEnumerator);
    }
}