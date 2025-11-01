using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class CombatAnalystBuilder : BaseCreatureBuilder
{
    private readonly Attack _everyTurnAttackIncrease;

    public CombatAnalystBuilder(Attack everyTurnAttackIncrease)
    {
        _everyTurnAttackIncrease = everyTurnAttackIncrease;
    }

    protected override ICreature BuildCore()
    {
        return new IncreaseAttackEveryAttackModifier(
            new SimpleCreature(Health, Attack),
            _everyTurnAttackIncrease);
    }
}