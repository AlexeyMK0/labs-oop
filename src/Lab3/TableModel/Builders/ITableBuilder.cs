using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel.CreatureSelector;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public interface ITableBuilder
{
    void AddCreature(ICreature creature);

    void WithAttackingSelector(ICreatureSelector selector);

    void WithDefendingSelector(ICreatureSelector selector);

    Table Build();
}