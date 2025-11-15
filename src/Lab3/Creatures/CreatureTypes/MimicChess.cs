using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public class MimicChess : CreatureBase
{
    public MimicChess(Health health, Attack attack) : base(health, attack)
    {
    }

    public override void AttackOther(ICreature other)
    {
        TryStealAttack(other);
        TryStealHp(other);
        base.AttackOther(other);
    }

    public override ICreature Clone()
    {
        return new MimicChess(Health, Attack);
    }

    private void TryStealAttack(ICreature other)
    {
        if (other.Attack > Attack)
        {
            SetAttack(other.Attack);
        }
    }

    private void TryStealHp(ICreature other)
    {
        if (other.Health > Health)
        {
            SetHealth(other.Health);
        }
    }
}