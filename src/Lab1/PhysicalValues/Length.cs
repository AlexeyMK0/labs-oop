namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Length
{
    public static Length Zero { get; } = FromMetres(0);

    private Length(double inMetres)
    {
        Metres = inMetres;
    }

    public static Length FromMetres(double metres)
    {
        return new Length(metres);
    }

    public static Length Create(Time time, Speed speed)
    {
        return FromMetres(time.Seconds * speed.MetresPerSecond);
    }

    public double Metres { get; }

    public static Length operator +(Length l1, Length l2)
    {
        return FromMetres(l1.Metres + l2.Metres);
    }

    public static bool operator <(Length l1, Length l2)
    {
        return l1.Metres < l2.Metres;
    }

    public static bool operator >(Length l1, Length l2)
    {
        return l1.Metres > l2.Metres;
    }

    public static bool operator <=(Length l1, Length l2)
    {
        return l1 < l2 || l1.Equals(l2);
    }

    public static bool operator >=(Length l1, Length l2)
    {
        return l1 > l2 || l1.Equals(l2);
    }
}