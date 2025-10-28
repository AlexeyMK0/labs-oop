using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

public class ViciousWarriorBuilder : ICreatureBuilder
{
    private Health _health;

    private Attack _attack;

    public ICreatureBuilder WithHealth(Health health)
    {
        _health = health;
        return this;
    }

    public ICreatureBuilder WithAttack(Attack attack)
    {
        _attack = attack;
        return this;
    }
    
    public ICreature Build()
    {
        return new DoubleAttackEveryDamageReceiveDecorator(new SimpleCreature(_health, _attack));
    }
}