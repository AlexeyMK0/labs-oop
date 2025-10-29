using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class ViciousWarriorBuilder : BaseCreatureBuilder
{
    public ViciousWarriorBuilder()
    {
    }

    public override ICreature Build()
    {
        // TODO: add factory in the constructor
        ICreature currentCreature = new DoubleAttackEveryDamageReceiveDecorator(new SimpleCreature(Health, Attack));
        foreach (IModifierFactory modifier in Modifiers)
        {
            currentCreature = modifier.Create(currentCreature);
        }

        return currentCreature;
    }
}