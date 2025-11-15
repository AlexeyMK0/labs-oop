using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public class UndyingNightmare : CreatureBase
{
    private readonly Health _rebornHealth;

    private bool _wasKilled;

    public UndyingNightmare(Health health, Attack attack, Health rebornHealth) : base(health, attack)
    {
        _rebornHealth = rebornHealth;
        _wasKilled = false;
    }

    public override void ReceiveAttack(Attack attack)
    {
        base.ReceiveAttack(attack);
        if (!IsAlive && !_wasKilled)
        {
            Reborn(_rebornHealth);
            _wasKilled = true;
        }
    }

    public override ICreature Clone()
    {
        return new UndyingNightmare(Health, Attack, _rebornHealth);
    }

    private void Reborn(Health rebornHealth)
    {
        SetHp(rebornHealth);
    }
}