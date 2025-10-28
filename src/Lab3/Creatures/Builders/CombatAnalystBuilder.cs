using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

public class CombatAnalystBuilder : ICreatureBuilder
{
    private readonly Attack _everyTurnAttackIncrease;

    private Health _health;

    private Attack _attack;

    public CombatAnalystBuilder(Attack everyTurnAttackIncrease)
    {
        _everyTurnAttackIncrease = everyTurnAttackIncrease;
    }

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
        return new IncreaseAttackEveryAttackDecorator(
            new SimpleCreature(_health, _attack),
            _everyTurnAttackIncrease);
    }
}