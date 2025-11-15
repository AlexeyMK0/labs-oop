using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class CombatAnalystBuilderFactory : ICreatureBuilderFactory
{
    public Attack DefaultAttack { get; init; } = new Attack(2);

    public Health DefaultHealth { get; init; } = new Health(4);

    private readonly Attack _attackIncrease;

    public CombatAnalystBuilderFactory(Attack attackIncrease)
    {
        _attackIncrease = attackIncrease;
    }

    public ICreatureBuilder CreateBuilder()
    {
        return new CombatAnalystBuilder(_attackIncrease).WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}