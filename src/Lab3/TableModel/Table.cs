using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel;

public class Table
{
    private readonly IEnumerable<ICreature> _creatures;

    public Table(IEnumerable<ICreature> creatures)
    {
        _creatures = creatures;
    }

    public IEnumerable<ICreature> PossibleAttackTargets => _creatures.Where(c => c.IsAlive);

    public IEnumerable<ICreature> PossibleAttackingCreatures => _creatures.Where(c => c.IsAlive);
}