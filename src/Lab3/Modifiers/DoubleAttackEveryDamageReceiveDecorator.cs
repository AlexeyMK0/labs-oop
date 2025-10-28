using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class DoubleAttackEveryDamageReceiveDecorator : ICreature
{
    private readonly ICreature _creature;

    public DoubleAttackEveryDamageReceiveDecorator(ICreature creature)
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

    public void IncreaseAttack(Attack attack)
    {
        _creature.IncreaseAttack(attack);
    }

    public void DecreaseAttack(Attack attack)
    {
        _creature.DecreaseAttack(attack);
    }

    public void ReceiveAttack(Attack attack)
    {
        _creature.ReceiveAttack(attack);
        if (IsAlive)
        {
            // attack + attack = 2 * attack
            IncreaseAttack(attack);
        }
    }
}