using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

public interface ICreatureBuilder
{
    ICreatureBuilder WithHealth(Health health);

    ICreatureBuilder WithAttack(Attack attack);

    ICreatureBuilder AddModifier(IModifierFactory modifierFactory);

    ICreature Build();
}