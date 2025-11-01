namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class CombatAnalystBuilderFactory : ICreatureBuilderFactory
{
    private static readonly Attack DefaultAttack = new Attack(2);

    private static readonly Health DefaultHealth = new Health(4);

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