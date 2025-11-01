namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public sealed class MimicChessBuilderFactory : ICreatureBuilderFactory
{
    public ICreatureBuilder CreateBuilder()
    {
        return new MimicChessBuilder().WithAttack(new Attack(1)).WithHealth(new Health(1));
    }
}