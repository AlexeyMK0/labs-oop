namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

public interface IModifierFactory
{
    ICreature Create(ICreature creature);
}