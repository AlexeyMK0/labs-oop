using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal class UndyingNightmareBuilder : BaseCreatureBuilder
{
    private readonly Health _rebornHealth;

    public UndyingNightmareBuilder(Health rebornHealth)
    {
        _rebornHealth = rebornHealth;
    }

    public override ICreature Build()
    {
        // TODO: Add factory
        ICreature currentCreature = new UndyingNightmareDecorator(
            new SimpleCreature(Health, Attack), _rebornHealth);
        foreach (IModifierFactory modifierFactory in Modifiers)
        {
            currentCreature = modifierFactory.Create(currentCreature);
        }

        return currentCreature;
    }
}