using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public class AmuletMasterBuilderFactory : ICreatureBuilderFactory
{
    public Attack DefaultAttack { get; init; } = new Attack(5);

    public Health DefaultHealth { get; init; } = new Health(2);

    public ICreatureBuilder CreateBuilder()
    {
        return new AmuletMasterBuilder()
            .WithHealth(DefaultHealth)
            .WithAttack(DefaultAttack)
            .AddModifier(new MagicShieldFactory())
            .AddModifier(new AttackMasteryFactory());
    }
}