using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class ViciousWarriorBuilderFactory : ICreatureBuilderFactory
{
    public Attack DefaultAttack { get; init; } = new Attack(1);

    public Health DefaultHealth { get; init; } = new Health(6);

    public ICreatureBuilder CreateBuilder()
    {
        return new ViciousWarriorBuilder().WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}