using Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class ViciousWarriorBuilder : BaseCreatureBuilder
{
    private const int DefaultMultiplyCoefficient = 2;

    protected override ICreature BuildCore()
    {
        return new ViciousWarrior(Health, Attack, DefaultMultiplyCoefficient);
    }
}