namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class UndyingNightmareBuilderFactory : ICreatureBuilderFactory
{
    private readonly Health _rebornHealth;

    public UndyingNightmareBuilderFactory(Health rebornHealth)
    {
        _rebornHealth = rebornHealth;
    }

    public ICreatureBuilder CreateBuilder()
    {
        return new UndyingNightmareBuilder(_rebornHealth).WithAttack(new Attack(4)).WithHealth(new Health(4));
    }
}