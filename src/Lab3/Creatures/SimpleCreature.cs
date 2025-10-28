namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures;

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

    public void IncreaseAttack(Attack attack)
    {
        Attack = Attack.Add(attack);
    }

    public void DecreaseAttack(Attack attack)
    {
        Attack = Attack.Sub(attack);
    }
}