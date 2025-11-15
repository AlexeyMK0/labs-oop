using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public class CombatAnalyst : CreatureBase
{
    private readonly Attack _everyAttackIncrease;

    public CombatAnalyst(Health health, Attack attack, Attack everyAttackIncrease) : base(health, attack)
    {
        _everyAttackIncrease = everyAttackIncrease;
    }

    public override void AttackOther(ICreature other)
    {
        SetAttack(Attack.IncreasedBy(_everyAttackIncrease));
        base.AttackOther(other);
    }

    public override ICreature Clone()
    {
        return new CombatAnalyst(Health, Attack, _everyAttackIncrease);
    }
}