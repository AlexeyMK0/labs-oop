using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public sealed class LimitedCreaturesTableBuilder : ITableBuilder
{
    private readonly int _maxCreatureNumber;

    private readonly List<ICreature> _creatures = [];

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

    public Table Build()
    {
        return new Table(_creatures);
    }
}