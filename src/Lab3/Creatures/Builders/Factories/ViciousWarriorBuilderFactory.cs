namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class ViciousWarriorBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new ViciousWarriorBuilder().WithAttack(new Attack(5)).WithHealth(new Health(2));
    }
}