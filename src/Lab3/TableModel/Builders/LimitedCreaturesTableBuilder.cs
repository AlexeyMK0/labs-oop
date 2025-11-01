using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Potions;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public sealed class LimitedCreaturesTableBuilder : ITableBuilder
{
    private readonly int _maxCreatureNumber;

    private readonly HashSet<ICreature> _creatures = [];

    public LimitedCreaturesTableBuilder(int maxCreatureNumber)
    {
        _maxCreatureNumber = maxCreatureNumber;
    }

    public void AddCreature(ICreature creature)
    {
        if (_creatures.Count >= _maxCreatureNumber)
            throw new ArgumentException("Too many creatures");

        _creatures.Add(creature);
    }

    public ICreature ApplyPotion(IPotion potion, ICreature creature)
    {
        if (!_creatures.Contains(creature))
            throw new ArgumentException("Creature not found");

        _creatures.Remove(creature);
        ICreature newCreature = potion.Apply(creature);
        _creatures.Add(newCreature);
        return newCreature;
    }

    public Table Build()
    {
        return new Table(_creatures.Select(c => c.Clone()));
    }
}