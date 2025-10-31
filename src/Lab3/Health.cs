namespace Itmo.ObjectOrientedProgramming.Lab3;

public readonly record struct Health
{
    public int Value { get; }

    public Health(int value)
    {
        Value = value;
    }

    public Health Add(Health other)
    {
        return new Health(Value + other.Value);
    }

    public Health Sub(Health other)
    {
        return new Health(Value - other.Value);
    }

    public Health ReceiveAttack(Attack attack)
    {
        return new Health(Value - attack.Value);
    }

    public static bool operator <(Health left, Health right)
        => left.Value < right.Value;

    public static bool operator >(Health left, Health right)
        => left.Value > right.Value;
}