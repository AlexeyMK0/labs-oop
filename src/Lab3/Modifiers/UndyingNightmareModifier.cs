using Itmo.ObjectOrientedProgramming.Lab3.Creatures;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public class UndyingNightmareModifier : ICreatureModifier
{
    private readonly ICreature _creature;

    private readonly Health _rebornHealth;

    private bool _wasKilled = false;

    public UndyingNightmareModifier(ICreature creature, Health rebornHealth)
    {
        _creature = creature;
        _rebornHealth = rebornHealth;
    }

    public Health Health => _creature.Health;

    public Attack Attack => _creature.Attack;

    public bool IsAlive => _creature.IsAlive;

    public void AttackOther(ICreature other)
    {
        _creature.AttackOther(other);
    }

    public void SetAttack(Attack attack)
    {
        _creature.SetAttack(attack);
    }

    public void SetHp(Health health)
    {
        _creature.SetHp(health);
    }

    public void ReceiveAttack(Attack attack)
    {
        _creature.ReceiveAttack(attack);
        if (!IsAlive && !_wasKilled)
        {
            Reborn(_rebornHealth);
            _wasKilled = true;
        }
    }

    public ICreature Clone()
    {
        return new UndyingNightmareModifier(_creature.Clone(), _rebornHealth);
    }

    private void Reborn(Health health)
    {
        SetHp(health);
    }
}