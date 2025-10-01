namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Speed
{
    public static Speed Zero { get; } = FromMetresPerSecond(0);

    private Speed(double inMetresPerSecond)
    {
        MetresPerSecond = inMetresPerSecond;
    }

    public static Speed FromMetresPerSecond(double inMetresPerSecond)
    {
        return new Speed(inMetresPerSecond);
    }

    public static Speed Create(Time time, Acceleration acceleration)
    {
        return FromMetresPerSecond(time.Seconds * acceleration.MetresPerSquareSecond);
    }

    public static Speed operator +(Speed s1, Speed s2)
    {
        return FromMetresPerSecond(s1.MetresPerSecond + s2.MetresPerSecond);
    }

    public static bool operator <(Speed s1, Speed s2)
    {
        return s1.MetresPerSecond < s2.MetresPerSecond;
    }

    public static bool operator >(Speed s1, Speed s2)
    {
        return s1.MetresPerSecond > s2.MetresPerSecond;
    }

    public static bool operator <=(Speed s1, Speed s2)
    {
        return s1.Equals(s2) || s1 < s2;
    }

    public static bool operator >=(Speed s1, Speed s2)
    {
        return s1.Equals(s2) || s1 > s2;
    }

    public double MetresPerSecond { get; }
}