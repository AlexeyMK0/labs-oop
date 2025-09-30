namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public struct Length
{
    private Length(double inMetres)
    {
        Metres = inMetres;
    }

    public static Length FromMetres(double metres)
    {
        return new Length(metres);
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
}