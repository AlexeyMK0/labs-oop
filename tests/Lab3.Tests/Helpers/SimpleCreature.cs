using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Tests.Helpers;

public sealed class SimpleCreature : ICreature
{
    public Health Health { get; private set; }

    public Attack Attack { get; private set; }

    public bool IsAlive => Health.Value > 0;

    public SimpleCreature(Health health, Attack attack)
    {
        Health = health;
        Attack = attack;
    }

    public void AttackOther(ICreature other)
    {
        /*if (!IsAlive || Attack.Value <= 0 || !other.IsAlive)
            return;
        */
        other.ReceiveAttack(Attack);
    }

    public void ReceiveAttack(Attack attack)
    {
        Health = Health.ReceiveAttack(attack);
    }

    public void SetAttack(Attack attack)
    {
        Attack = attack;
    }

    public void SetHealth(Health health)
    {
        Health = health;
    }

    public ICreature Clone()
    {
        return new SimpleCreature(Health, Attack);
    }
}