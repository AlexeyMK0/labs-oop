using Itmo.ObjectOrientedProgramming.Lab3.Creatures.ModifierFactory;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.Builders;

internal abstract class BaseCreatureBuilder : ICreatureBuilder
{
    private readonly List<IModifierFactory> _modifiers = [];

    protected Health Health { get; private set; }

    protected Attack Attack { get; private set; }

    protected IEnumerable<IModifierFactory> Modifiers => _modifiers;

    public ICreatureBuilder WithHealth(Health health)
    {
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

    public abstract ICreature Build();
}