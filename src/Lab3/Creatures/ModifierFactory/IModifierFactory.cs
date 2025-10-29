using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

public interface IModifierFactory
{
    ICreatureModifier Create(ICreature creature);
}