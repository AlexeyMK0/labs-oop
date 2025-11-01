using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class MimicChessBuilder : BaseCreatureBuilder
{
    protected override ICreature BuildCore()
    {
        return new StealHpModifier(new StealAttackModifier(new SimpleCreature(Health, Attack)));
    }
}