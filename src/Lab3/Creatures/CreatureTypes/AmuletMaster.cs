using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public class AmuletMaster : CreatureBase
{
    public AmuletMaster(Health health, Attack attack) : base(health, attack)
    {
    }

    public override ICreature Clone()
    {
        return new AmuletMaster(Health, Attack);
    }
}