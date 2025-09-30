namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public struct Mass
{
    private Mass(double inKilograms)
    {
        Kilograms = inKilograms;
    }

    public static Mass FromKilograms(double inKilograms)
    {
        return new Mass(inKilograms);
    }

    public double Kilograms { get; }
}
