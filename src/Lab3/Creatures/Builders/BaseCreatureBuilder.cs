using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal abstract class BaseCreatureBuilder : ICreatureBuilder
{
    private readonly List<IModifierFactory> _modifiers = [];

    protected Health? Health { get; private set; }

    protected Attack? Attack { get; private set; }

    public ICreatureBuilder WithHealth(Health health)
    {
        if (health < Health.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(health), health, "Character Health cannot be less than zero.");
        }

        Health = health;
        return this;
    }

    public ICreatureBuilder WithAttack(Attack attack)
    {
        Attack = attack;
        return this;
    }

    public ICreatureBuilder AddModifier(IModifierFactory modifierFactory)
    {
        _modifiers.Add(modifierFactory);
        return this;
    }

    public ICreature Build()
    {
        ICreature currentCreature = BuildCore();
        foreach (IModifierFactory modifier in _modifiers)
        {
            currentCreature = modifier.Create(currentCreature);
        }

        return currentCreature;
    }

    protected abstract ICreature BuildCore();
}