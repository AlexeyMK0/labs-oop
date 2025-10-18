namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Time
{
    public static Time Zero { get; } = FromSeconds(0);

    private Time(double inSeconds)
    {
        Seconds = inSeconds;
    }

    public static Time FromSeconds(double inSeconds)
    {
        return new Time(inSeconds);
    }

    public double Seconds { get; }

    public static Time operator +(Time t1, Time t2)
    {
        return FromSeconds(t1.Seconds + t2.Seconds);
    }

    public override readonly string ToString()
    {
        return Seconds + "s";
    }
}