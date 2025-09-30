namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public struct Speed
{
    private Speed(double inMetresPerSecond)
    {
        MetresPerSecond = inMetresPerSecond;
    }

    public static Speed FromMetresPerSecond(double inMetresPerSecond)
    {
        return new Speed(inMetresPerSecond);
    }

    public double MetresPerSecond { get; }
}