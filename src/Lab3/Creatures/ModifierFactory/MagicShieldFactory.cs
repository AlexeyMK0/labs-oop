using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

public sealed class MagicShieldFactory : IModifierFactory
{
    public ICreature Create(ICreature creature)
    {
        return new MagicShieldModifier(creature);
    }
}