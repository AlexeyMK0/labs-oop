using Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab3.Creatures.CreatureTypes;

public class ViciousWarrior : CreatureBase
{
    private readonly int _attackMultiplyCoefficient;

    public ViciousWarrior(Health health, Attack attack, int attackMultiplyCoefficient) : base(health, attack)
    {
        _attackMultiplyCoefficient = attackMultiplyCoefficient;
    }

    public override void ReceiveAttack(Attack attack)
    {
        base.ReceiveAttack(attack);
        if (IsAlive)
        {
            SetAttack(Attack.MultipliedBy(_attackMultiplyCoefficient));
        }
    }

    public override ICreature Clone()
    {
        return new ViciousWarrior(Health, Attack, _attackMultiplyCoefficient);
    }
}