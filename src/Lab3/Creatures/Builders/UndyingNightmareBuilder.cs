using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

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
        return new UndyingNightmare(Health, Attack, _rebornHealth);
    }
}