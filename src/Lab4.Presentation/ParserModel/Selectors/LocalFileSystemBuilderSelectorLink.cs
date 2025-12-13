using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.FileSystems;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public class LocalFileSystemBuilderSelectorLink : SelectorLinkBase<IFileSystem>
{
    private const string LocalModeName = "local";

    public override IFileSystem? TrySelect(string mode)
    {
        if (mode == LocalModeName)
        {
            return new LocalFileSystem();
        }

        return CallNext(mode);
    }
}