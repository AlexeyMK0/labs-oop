namespace Itmo.ObjectOrientedProgramming.Lab3;

public readonly record struct Attack
{
    public static Attack Zero { get; } = new Attack(0);

    public int Value { get; }

    public Attack(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value, nameof(value));
        Value = value;
    }

    public Attack IncreasedBy(Attack other)
    {
        return new Attack(Value + other.Value);
    }

    public Attack DecreasedBy(Attack other)
    {
        return new Attack(Value - other.Value);
    }

    public Attack MultipliedBy(int koef)
    {
        return new Attack(Value * koef);
    }

    public static bool operator <(Attack left, Attack right)
        => left.Value < right.Value;

    public static bool operator >(Attack left, Attack right)
        => left.Value > right.Value;
}