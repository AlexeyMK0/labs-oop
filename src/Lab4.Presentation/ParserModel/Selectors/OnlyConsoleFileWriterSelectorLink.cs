using Itmo.ObjectOrientedProgramming.Lab4.Presentation.FileWriters;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ParserModel.Selectors;

public class OnlyConsoleFileWriterSelectorLink : SelectorLinkBase<IFromStreamWriter>
{
    private const string ConsoleMode = "console";

    public override IFromStreamWriter? TrySelect(string mode)
    {
        if (mode == ConsoleMode)
        {
            return new SimpleAllTextToTextWriterWriter(Console.Out);
        }

        return CallNext(mode);
    }
}