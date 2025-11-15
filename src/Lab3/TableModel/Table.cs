using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Potions;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel.CreatureSelector;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel;

public class Table
{
    private readonly List<ICreature> _creatures;

    private readonly ICreatureSelector _attackingSelector;

    private readonly ICreatureSelector _defendingSelector;

    public Table(IEnumerable<ICreature> creatures, ICreatureSelector attackingSelector, ICreatureSelector defendingSelector)
    {
        _creatures = new List<ICreature>(creatures);
        _attackingSelector = attackingSelector;
        _defendingSelector = defendingSelector;
    }

    public ICreature? TryGetAttackTarget()
    {
        return _defendingSelector.SelectCreature(PossibleAttackTargets);
    }

    public ICreature? TryGetAttackingCreature()
    {
        return _attackingSelector.SelectCreature(PossibleAttackingCreatures);
    }

    public Table Clone()
    {
        return new Table(_creatures.Select(creature => creature.Clone()),  _attackingSelector, _defendingSelector);
    }

    public ICreature ApplyPotion(IPotion potion, ICreature creature)
    {
        int elemIndex = _creatures.IndexOf(creature);
        if (elemIndex == -1)
            throw new ArgumentException("Creature not found");

        _creatures[elemIndex] = potion.Apply(_creatures[elemIndex]);
        return _creatures[elemIndex];
    }

    private IEnumerable<ICreature> PossibleAttackTargets => _creatures.Where(c => c.IsAlive);

    private IEnumerable<ICreature> PossibleAttackingCreatures => _creatures.Where(
        c => c.IsAlive && c.Attack > Attack.Zero);
}