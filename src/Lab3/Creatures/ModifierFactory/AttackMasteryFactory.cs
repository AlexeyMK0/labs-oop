using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

public sealed class AttackMasteryFactory : IModifierFactory
{
    public ICreatureModifier Create(ICreature creature)
    {
        return new AttackMasteryModifier(creature);
    }
}