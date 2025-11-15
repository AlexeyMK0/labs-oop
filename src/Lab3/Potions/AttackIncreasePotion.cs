using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Potions;

public sealed class AttackIncreasePotion : IPotion
{
    private readonly Attack _attackIncrease;

    public AttackIncreasePotion(Attack attackIncrease)
    {
        _attackIncrease = attackIncrease;
    }

    public ICreature Apply(ICreature creature)
    {
        creature.SetAttack(creature.Attack.IncreasedBy(_attackIncrease));
        return creature;
    }
}