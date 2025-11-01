using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Potions;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public interface ITableBuilder
{
    void AddCreature(ICreature creature);

    ICreature ApplyPotion(IPotion potion, ICreature creature);

    Table Build();
}