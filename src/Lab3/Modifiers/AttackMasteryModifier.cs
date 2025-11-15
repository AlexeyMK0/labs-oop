using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class AttackMasteryModifier : ICreature
{
    private readonly ICreature _creature;

    public AttackMasteryModifier(ICreature creature)
    {
        _creature = creature;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        _creature.AttackOther(other);
        if (other.IsAlive)
        {
            _creature.AttackOther(other);
        }
    }

    public void SetAttack(Attack attack)
    {
        _creature.SetAttack(attack);
    }

    public void SetHealth(Health health)
    {
        _creature.SetHealth(health);
    }

    public void ReceiveAttack(Attack attack)
    {
        _creature.ReceiveAttack(attack);
    }

    public ICreature Clone()
    {
        return new AttackMasteryModifier(_creature.Clone());
    }
}