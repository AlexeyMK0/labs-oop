using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class MimicChessBuilder : BaseCreatureBuilder
{
    protected override ICreature BuildCore()
    {
        return new MimicChess(Health, Attack);
    }
}