using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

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
        return new CombatAnalyst(Health, Attack, _everyTurnAttackIncrease);
    }
}