using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.PositionalLinks;

public class NewNameArgumentParserLink<TBuilder> : PositionalArgumentParserLinkBase<TBuilder>
    where TBuilder : INewNameRequiredCommandBuilder
{
    public override PositionalArgumentsProcessingResult Execute(TBuilder commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        commandBuilder.WithNewName(tokenEnumerator.Current.Value);
        return CallNext(commandBuilder, tokenEnumerator);
    }
}