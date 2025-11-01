using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel;

public class Table
{
    private readonly IEnumerable<ICreature> _creatures;

    public Table(IEnumerable<ICreature> creatures)
    {
        _creatures = creatures;
    }

    public ICreature? TryGetAttackTarget()
    {
        var possibleAttackTargets = PossibleAttackTargets.ToList();
        if (possibleAttackTargets.Count == 0)
            return null;

        return possibleAttackTargets[RandomNumberGenerator.GetInt32(0, possibleAttackTargets.Count)];
    }

    public ICreature? TryGetAttackingCreature()
    {
        var possibleAttackingCreatures = PossibleAttackingCreatures.ToList();
        if (possibleAttackingCreatures.Count == 0)
            return null;

        return possibleAttackingCreatures[RandomNumberGenerator.GetInt32(0, possibleAttackingCreatures.Count)];
    }

    private IEnumerable<ICreature> PossibleAttackTargets => _creatures.Where(c => c.IsAlive);

    private IEnumerable<ICreature> PossibleAttackingCreatures => _creatures.Where(
        c => c.IsAlive && c.Attack > Attack.Zero);
}