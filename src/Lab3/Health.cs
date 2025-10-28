namespace Itmo.ObjectOrientedProgramming.Lab3;

public record struct Health
{
    public int Value { get; }

    public Health(int value)
    {
        Value = value;
    }

    public Health ReceiveAttack(Attack attack)
    {
        return new Health(Value - attack.Value);
    }
}