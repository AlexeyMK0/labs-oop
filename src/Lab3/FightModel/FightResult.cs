using Itmo.ObjectOrientedProgramming.Lab3.TableModel;

namespace Itmo.ObjectOrientedProgramming.Lab3.FightModel;

public abstract record FightResult
{
    private FightResult() { }

    public sealed record OneWin(Table WinnerTable) : FightResult { }

    public sealed record Draw : FightResult { }
}