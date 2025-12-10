using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public class SourceArgumentParseLink<T> : PositionalArgumentParserLinkBase<T>
    where T : ISourcePathRequiredCommandBuilder
{
    public override PositionalArgumentsProcessingResult Execute(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        commandBuilder.WithSource(tokenEnumerator.Current.Value);
        return CallNext(commandBuilder, tokenEnumerator);
    }
}