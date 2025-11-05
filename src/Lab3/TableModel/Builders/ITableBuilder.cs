using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public interface ITableBuilder
{
    void AddCreature(ICreature creature);

    Table Build();
}