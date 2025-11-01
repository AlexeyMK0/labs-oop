using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class ViciousWarriorBuilder : BaseCreatureBuilder
{
    protected override ICreature BuildCore()
    {
        return new DoubleAttackEveryDamageReceiveModifier(new SimpleCreature(Health, Attack));
    }
}