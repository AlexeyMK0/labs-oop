namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

public interface ICreature
{
    Health Health { get; }

    Attack Attack { get; }

    bool IsAlive { get; }

    void AttackOther(ICreature other);

    void IncreaseAttack(Attack attack);

    void DecreaseAttack(Attack attack);

    void ReceiveAttack(Attack attack);
}