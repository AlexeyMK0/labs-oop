using Itmo.ObjectOrientedProgramming.Lab3.Creatures;
using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Modifiers;

public sealed class MagicShieldModifier : ICreature
{
    private readonly ICreature _creature;

    private bool _isUsed = false;

    public MagicShieldModifier(ICreature creature)
    {
        _creature = creature;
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
        if (!_isUsed)
        {
            _isUsed = true;
            return;
        }

        _creature.ReceiveAttack(attack);
    }

    public ICreature Clone()
    {
        return new MagicShieldModifier(_creature.Clone());
    }
}