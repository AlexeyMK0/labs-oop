namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class MimicChessBuilderFactory : ICreatureBuilderFactory
{
    private static readonly Attack DefaultAttack = new Attack(1);

    private static readonly Health DefaultHealth = new Health(1);

    public ICreatureBuilder CreateBuilder()
    {
        return new MimicChessBuilder().WithAttack(DefaultAttack).WithHealth(DefaultHealth);
    }
}