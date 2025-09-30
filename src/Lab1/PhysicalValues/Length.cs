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
}