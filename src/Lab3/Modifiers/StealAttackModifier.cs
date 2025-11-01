using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class StealAttackModifier : ICreatureModifier
{
    private readonly ICreature _creature;

    public StealAttackModifier(ICreature creature)
    {
        _creature = creature;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        TryStealAttack(other);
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
        return new StealAttackModifier(_creature.Clone());
    }

    private void TryStealAttack(ICreature other)
    {
        if (other.Attack > _creature.Attack)
        {
            SetAttack(other.Attack);
        }
    }
}