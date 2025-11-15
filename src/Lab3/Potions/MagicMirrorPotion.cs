using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Potions;

public sealed class MagicMirrorPotion : IPotion
{
    public ICreature Apply(ICreature creature)
    {
        Health health = creature.Health;
        Attack attack = creature.Attack;
        var newHealth = new Health(attack.Value);
        var newAttack = new Attack(health.Value);
        creature.SetHealth(newHealth);
        creature.SetAttack(newAttack);
        return creature;
    }
}