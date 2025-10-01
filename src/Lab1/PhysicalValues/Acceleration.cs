namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Acceleration
{
    public static Acceleration Zero { get; } = FromMetresPerSquareSecond(0);

    private Acceleration(double metresPerSquareSecond)
    {
        MetresPerSquareSecond = metresPerSquareSecond;
    }

    public static Acceleration FromMetresPerSquareSecond(double metresPerSquareSecond)
    {
        return new Acceleration(metresPerSquareSecond);
    }

    public static Acceleration Create(Force force, Mass mass)
    {
        if (mass.Equals(Zero))
        {
            throw new ArgumentException("Cannot create acceleration from Zero mass");
        }

        return FromMetresPerSquareSecond(force.Newtons / mass.Kilograms);
    }

    public double MetresPerSquareSecond { get; }
}