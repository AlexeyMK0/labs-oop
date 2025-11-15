using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.TableModel.CreatureSelector;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel.Builders;

public sealed class LimitedCreaturesTableBuilder : ITableBuilder
{
    private readonly int _maxCreatureNumber;

    private readonly List<ICreature> _creatures = [];

    private ICreatureSelector _attackingSelector = new RandomCreatureSelector();

    private ICreatureSelector _defendingSelector = new RandomCreatureSelector();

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

    public void WithAttackingSelector(ICreatureSelector selector)
    {
        _attackingSelector = selector;
    }

    public void WithDefendingSelector(ICreatureSelector selector)
    {
        _defendingSelector = selector;
    }

    public Table Build()
    {
        return new Table(_creatures,  _attackingSelector, _defendingSelector);
    }
}