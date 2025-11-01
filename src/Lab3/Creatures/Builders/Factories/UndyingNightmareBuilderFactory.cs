namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class UndyingNightmareBuilderFactory : ICreatureBuilderFactory
{
    private static readonly Attack DefaultAttack = new Attack(4);

    private static readonly Health DefaultHealth = new Health(4);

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