using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal sealed class CombatAnalystBuilder : BaseCreatureBuilder
{
    private readonly Attack _everyTurnAttackIncrease;

    public CombatAnalystBuilder(Attack everyTurnAttackIncrease)
    {
        _everyTurnAttackIncrease = everyTurnAttackIncrease;
    }

    public override ICreature Build()
    {
        // TODO: add factory in the constructor
        ICreature currentCreature = new IncreaseAttackEveryAttackDecorator(
            new SimpleCreature(Health, Attack),
            _everyTurnAttackIncrease);

        foreach (IModifierFactory modifier in Modifiers)
        {
            currentCreature = modifier.Create(currentCreature);
        }

        return currentCreature;
    }
}