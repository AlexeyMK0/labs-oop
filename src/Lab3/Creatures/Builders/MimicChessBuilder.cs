using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class MimicChessBuilder : BaseCreatureBuilder
{
    public override ICreature Build()
    {
        // TODO: Add factory
        ICreature currentCreature = new StealHpDecorator(new StealAttackDecorator(new SimpleCreature(Health, Attack)));
        foreach (IModifierFactory modifierFactory in Modifiers)
        {
            currentCreature = modifierFactory.Create(currentCreature);
        }

        return currentCreature;
    }
}