using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public abstract class CreatureBase : ICreature
{
    protected CreatureBase(Health health, Attack attack)
    {
        if (health < Health.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(health), health, "Character health less than zero.");
        }

        Health = health;
        Attack = attack;
    }

    public Health Health { get; private set; }

    public Attack Attack { get; private set; }

    public bool IsAlive => Health.Value > 0;

    public virtual void AttackOther(ICreature other)
    {
        other.ReceiveAttack(Attack);
    }

    public void SetAttack(Attack attack)
    {
        Attack = attack;
    }

    public void SetHealth(Health health)
    {
        Health = health;
    }

    public virtual void ReceiveAttack(Attack attack)
    {
        Health = Health.ReceiveAttack(attack);
    }

    public abstract ICreature Clone();
}