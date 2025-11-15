using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class UndyingNightmareBuilderFactory : ICreatureBuilderFactory
{
    public Attack DefaultAttack { get; init; } = new Attack(4);

    public Health DefaultHealth { get; init; } = new Health(4);

    private readonly Health _rebornHealth;

    public UndyingNightmareBuilderFactory(Health rebornHealth)
    {
        _rebornHealth = rebornHealth;
    }

    public ICreatureBuilder CreateBuilder()
    {
        return new UndyingNightmareBuilder(_rebornHealth).WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}