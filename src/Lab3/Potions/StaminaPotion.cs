using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Potions;

public sealed class StaminaPotion : IPotion
{
    private readonly Health _healthRecovery;

    public StaminaPotion(Health healthRecovery)
    {
        _healthRecovery = healthRecovery;
    }

    public ICreature Apply(ICreature creature)
    {
        creature.SetHealth(creature.Health.IncreasedBy(_healthRecovery));
        return creature;
    }
}