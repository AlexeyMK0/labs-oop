namespace Itmo.ObjectOrientedProgramming.Lab3.ValueObjects;

public record Health
{
    public static Health Zero => new Health(0);

    public int Value { get; }

    public Health(int value)
    {
        Value = value;
    }

    public Health IncreasedBy(Health other)
    {
        return new Health(Value + other.Value);
    }

    public Health DecreasedBy(Health other)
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