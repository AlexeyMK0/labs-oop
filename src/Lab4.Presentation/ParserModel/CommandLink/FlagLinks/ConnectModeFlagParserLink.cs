using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.Builders.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.TokenModel;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.CommandLink.FlagLinks;

public class ConnectModeFlagParserLink<T> : FlagParserLinkBase<T>
    where T : IFileSystemBuilderRequiredBuilder
{
    private readonly ISelector<IFileSystemBuilder> _selector;

    public ConnectModeFlagParserLink(ISelector<IFileSystemBuilder> selector, string flagValue) : base(flagValue)
    {
        _selector = selector;
    }

    protected override FlagProcessingResult ParseValue(T commandBuilder, IEnumerator<Token> tokenEnumerator)
    {
        Token token = tokenEnumerator.Current;

        IFileSystemBuilder? builder = _selector.TrySelect(token.Value);
        if (builder is null)
            return new FlagProcessingResult.Failure($"Unknown connect mode {token.Value}");

        commandBuilder.WithFileSystemBuilder(builder);
        return new FlagProcessingResult.Success(tokenEnumerator.MoveNext());
    }
}