using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    Health Health { get; }

    Attack Attack { get; }

    bool IsAlive { get; }

    void AttackOther(ICreature other);

    void SetAttack(Attack attack);

    void SetHealth(Health health);

    void ReceiveAttack(Attack attack);

    ICreature Clone();
}