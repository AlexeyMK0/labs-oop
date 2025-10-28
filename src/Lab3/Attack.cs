namespace Itmo.ObjectOrientedProgramming.Lab3;

public struct Attack
{
    public int Value { get; }

    public Attack(int value)
    {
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
}