using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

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
        creature.SetHp(creature.Health.Add(_healthRecovery));
        return creature;
    }
}