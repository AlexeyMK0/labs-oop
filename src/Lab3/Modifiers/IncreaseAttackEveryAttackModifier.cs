using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class IncreaseAttackEveryAttackModifier : ICreature
{
    private readonly ICreature _creature;

    private readonly Attack _everyAttackIncrease;

    public IncreaseAttackEveryAttackModifier(ICreature creature, Attack everyAttackIncrease)
    {
        _creature = creature;
        _everyAttackIncrease = everyAttackIncrease;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        SetAttack(Attack.IncreasedBy(_everyAttackIncrease));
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
        return new IncreaseAttackEveryAttackModifier(_creature.Clone(), _everyAttackIncrease);
    }
}