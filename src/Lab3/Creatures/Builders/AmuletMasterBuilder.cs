using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal class AmuletMasterBuilder : BaseCreatureBuilder
{
    public override ICreature Build()
    {
        ICreature currentCreature =
            new MagicShieldModifier(new AttackMasteryModifier(new SimpleCreature(Health, Attack)));
        foreach (IModifierFactory modifier in Modifiers)
        {
            currentCreature = modifier.Create(currentCreature);
        }

        return currentCreature;
    }
}