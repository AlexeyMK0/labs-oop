using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public class ShowModeFlagParserLink<T> : FlagParserLinkBase<T>
    where T : IFileWriterRequiredCommandBuilder
{
    private readonly ISelector<IFromStreamWriter> _selector;

    public ShowModeFlagParserLink(string flagValue, ISelector<IFromStreamWriter> selector) : base(flagValue)
    {
        _selector = selector;
    }

    protected override FlagProcessingResult ParseValue(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        Token currentToken = tokenEnumerator.Current;

        IFromStreamWriter? writer = _selector.TrySelect(currentToken.Value);
        if (writer is null)
            return new FlagProcessingResult.Failure($"Unknown show mode: {currentToken.Value}");

        commandBuilder.WithFileWriter(writer);
        return new FlagProcessingResult.Success(tokenEnumerator.MoveNext());
    }
}