using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public class ConnectModeFlagParserLink<T> : FlagParserLinkBase<T>
    where T : IFileSystemRequiredBuilder
{
    private readonly ISelectorLink<IFileSystem> _selectorLink;

    public ConnectModeFlagParserLink(ISelectorLink<IFileSystem> selectorLink, string flagValue) : base(flagValue)
    {
        _selectorLink = selectorLink;
    }

    protected override FlagProcessingResult ParseValue(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        Token token = tokenEnumerator.Current;

        IFileSystem? builder = _selectorLink.TrySelect(token.Value);
        if (builder is null)
            return new FlagProcessingResult.Failure($"Unknown connect mode {token.Value}");

        commandBuilder.WithFileSystem(builder);
        return new FlagProcessingResult.Success(tokenEnumerator.MoveNext());
    }
}