namespace Itmo.ObjectOrientedProgramming.Lab3;

public readonly record struct Attack
{
    public int Value { get; }

    public Attack(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(value));
        Value = value;
    }

    public Attack Add(Attack other)
    {
        return new Attack(Value + other.Value);
    }

    public Attack Sub(Attack other)
    {
        return new Attack(Value - other.Value);
    }

    public Attack Mult(int koef)
    {
        return new Attack(Value * koef);
    }

    public static bool operator <(Attack left, Attack right)
        => left.Value < right.Value;

    public static bool operator >(Attack left, Attack right)
        => left.Value > right.Value;
}