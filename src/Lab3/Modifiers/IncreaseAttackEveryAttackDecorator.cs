using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class IncreaseAttackEveryAttackDecorator : ICreature
{
    private readonly ICreature _creature;

    private readonly Attack _everyAttackIncrease;

    public IncreaseAttackEveryAttackDecorator(ICreature creature, Attack everyAttackIncrease)
    {
        _creature = creature;
        _everyAttackIncrease = everyAttackIncrease;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        IncreaseAttack(_everyAttackIncrease);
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
    }
}