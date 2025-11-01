using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal class UndyingNightmareBuilder : BaseCreatureBuilder
{
    private readonly Health _rebornHealth;

    public UndyingNightmareBuilder(Health rebornHealth)
    {
        _rebornHealth = rebornHealth;
    }

    protected override ICreature BuildCore()
    {
        return new UndyingNightmareModifier(
            new SimpleCreature(Health, Attack), _rebornHealth);
    }
}