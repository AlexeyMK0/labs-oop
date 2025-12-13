using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public class OnlyLocalFileSystemBuilderSelectorLink : SelectorLinkBase<IFileSystemBuilder>
{
    private const string LocalModeName = "local";

    public override IFileSystemBuilder? TrySelect(string mode)
    {
        if (mode == LocalModeName)
        {
            return new LocalFileSystemBuilder();
        }

        return CallNext(mode);
    }
}