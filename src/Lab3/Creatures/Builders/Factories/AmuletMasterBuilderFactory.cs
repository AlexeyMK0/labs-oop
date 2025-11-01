namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders.Factories;

public class AmuletMasterBuilderFactory : ICreatureBuilderFactory
{
    private static readonly Attack DefaultAttack = new Attack(5);

    private static readonly Health DefaultHealth = new Health(2);

    public ICreatureBuilder CreateBuilder()
    {
        return new AmuletMasterBuilder().WithHealth(DefaultHealth).WithAttack(DefaultAttack);
    }
}