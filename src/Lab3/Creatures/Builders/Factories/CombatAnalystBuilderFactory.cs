namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class CombatAnalystBuilderFactory : ICreatureBuilderFactory
{
    private readonly Attack _attackIncrease;

    public CombatAnalystBuilderFactory(Attack attackIncrease)
    {
        _attackIncrease = attackIncrease;
    }

    public ICreatureBuilder CreateBuilder()
    {
        return new CombatAnalystBuilder(_attackIncrease).WithAttack(new Attack(2)).WithHealth(new Health(4));
    }
}