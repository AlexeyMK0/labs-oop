namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public struct Acceleration
{
    private Acceleration(double metresPerSquareSecond)
    {
        MetresPerSquareSecond = metresPerSquareSecond;
    }

    public static Acceleration FromMetresPerSquareSecond(double metresPerSquareSecond)
    {
        return new Acceleration(metresPerSquareSecond);
    }

    public double MetresPerSquareSecond { get; }
}