namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Mass
{
    private Mass(double inKilograms)
    {
        Kilograms = inKilograms;
    }

    public static Mass FromKilograms(double inKilograms)
    {
        if (inKilograms < 0)
        {
            throw new ArgumentException("Mass must be non-negative");
        }

        return new Mass(inKilograms);
    }

    public readonly Mass WithCoef(double coef)
    {
        return FromKilograms(Kilograms * coef);
    }

    public double Kilograms { get; }

    public static Mass operator +(Mass m1, Mass m2)
    {
        return FromKilograms(m1.Kilograms + m2.Kilograms);
    }
}
