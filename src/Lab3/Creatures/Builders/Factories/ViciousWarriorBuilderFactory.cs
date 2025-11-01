namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class ViciousWarriorBuilderFactory : ICreatureBuilderFactory
{
    private static readonly Attack DefaultAttack = new Attack(1);

    private static readonly Health DefaultHealth = new Health(6);

    public ICreatureBuilder CreateBuilder()
    {
        return new ViciousWarriorBuilder().WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}