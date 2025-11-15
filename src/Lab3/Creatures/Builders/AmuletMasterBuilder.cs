using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal class AmuletMasterBuilder : BaseCreatureBuilder
{
    protected override ICreature BuildCore()
    {
        return new AmuletMaster(
            Health ?? throw new ArgumentNullException(nameof(Health)),
            Attack ?? throw new ArgumentNullException(nameof(Attack)));
    }
}