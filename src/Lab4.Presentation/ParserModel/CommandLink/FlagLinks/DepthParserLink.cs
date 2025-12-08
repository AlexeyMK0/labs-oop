using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public class DepthParserLink<T> : FlagParserLinkBase<T>
    where T : IDepthRequiredCommandBuilder
{
    public DepthParserLink(string flagValue) : base(flagValue) { }

    protected override FlagProcessingResult ParseValue(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        Token token = tokenEnumerator.Current;

        if (!int.TryParse(token.Value, out int value) || value < 0)
        {
            return new FlagProcessingResult.Failure("Depth value must be non-negative integer");
        }

        commandBuilder.WithDepth(value);

        return new FlagProcessingResult.Success(tokenEnumerator.MoveNext());
    }
}