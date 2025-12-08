using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystemModel.StateBuilders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public class OnlyLocalFileSystemBuilderSelector : ISelector<IFileSystemBuilder>
{
    private const string LocalModeName = "local";

    public IFileSystemBuilder? TrySelect(string mode)
    {
        return mode == LocalModeName ? new LocalFileSystemBuilder() : null;
    }
}