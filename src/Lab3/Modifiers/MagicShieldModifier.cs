using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class MagicShieldModifier : ICreature
{
    private readonly ICreature _creature;

    private bool _isUsed;

    public MagicShieldModifier(ICreature creature) : this(creature, false)
    {
    }

    private MagicShieldModifier(ICreature creature, bool isUsed)
    {
        _creature = creature;
        _isUsed = isUsed;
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

    public void SetHealth(Health health)
    {
        _creature.SetHealth(health);
    }

    public void ReceiveAttack(Attack attack)
    {
        if (!_isUsed)
        {
            _isUsed = true;
            return;
        }

        _creature.ReceiveAttack(attack);
    }

    public ICreature Clone()
    {
        return new MagicShieldModifier(_creature.Clone(), _isUsed);
    }
}