using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class StealHpModifier : ICreatureModifier
{
    private readonly ICreature _creature;

    public StealHpModifier(ICreature creature)
    {
        _creature = creature;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        TryStealHp(other);
        _creature.AttackOther(other);
    }

    public void SetAttack(Attack attack)
    {
        _creature.SetAttack(attack);
    }

    public void SetHp(Health health)
    {
        _creature.SetHp(health);
    }

    public void ReceiveAttack(Attack attack)
    {
        _creature.ReceiveAttack(attack);
    }

    public ICreature Clone()
    {
        return new StealHpModifier(_creature.Clone());
    }

    private void TryStealHp(ICreature other)
    {
        if (other.Health > _creature.Health)
        {
            SetHp(other.Health);
        }
    }
}