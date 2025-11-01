using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.Potions;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.TableModel;

public class Table
{
    private readonly List<ICreature> _creatures;

    private Table(List<ICreature> creatures)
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

    public Table Clone()
    {
        return new Table(_creatures.Select(creature => creature.Clone()).ToList());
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

    public abstract class TableBuilderBase
    {
        private readonly List<ICreature> _creatures = [];

        public abstract void AddCreature(ICreature creature);

        public Table Build()
        {
            return new Table(_creatures);
        }
    }
}