using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class MimicChessBuilderFactory : ICreatureBuilderFactory
{
    public Attack DefaultAttack { get; init; } = new Attack(1);

    public Health DefaultHealth { get; init; } = new Health(1);

    public ICreatureBuilder CreateBuilder()
    {
        return new MimicChessBuilder().WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}