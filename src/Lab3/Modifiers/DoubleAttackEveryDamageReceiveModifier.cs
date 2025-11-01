using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class DoubleAttackEveryDamageReceiveModifier : ICreature
{
    private readonly ICreature _creature;

    public DoubleAttackEveryDamageReceiveModifier(ICreature creature)
    {
        _creature = creature;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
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
        if (IsAlive)
        {
            SetAttack(Attack.MultipliedBy(2));
        }
    }

    public ICreature Clone()
    {
        return new DoubleAttackEveryDamageReceiveModifier(_creature.Clone());
    }
}