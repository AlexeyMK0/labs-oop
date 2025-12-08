using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public class OnlyConsoleFileWriterSelector : ISelector<IFromStreamWriter>
{
    private const string ConsoleMode = "console";

    public IFromStreamWriter? TrySelect(string mode)
    {
        return mode == ConsoleMode ? new SimpleAllTextToTextWriterWriter(Console.Out) : null;
    }
}