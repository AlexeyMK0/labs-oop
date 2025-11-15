using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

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
        return new CombatAnalyst(
            Health ?? throw new ArgumentNullException(nameof(Health)),
            Attack ?? throw new ArgumentNullException(nameof(Attack)),
            _everyTurnAttackIncrease);
    }
}