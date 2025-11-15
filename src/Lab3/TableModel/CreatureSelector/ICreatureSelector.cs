using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.CreatureSelector;

public interface ICreatureSelector
{
    ICreature? SelectCreature(IEnumerable<ICreature> creatures);
}