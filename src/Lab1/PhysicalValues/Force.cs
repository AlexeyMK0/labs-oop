namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public struct Force
{
    private Force(double inNewtons)
    {
        Newtons = inNewtons;
    }

    public static Force FromNewtons(double newtons)
    {
        return new Force(newtons);
    }

    public double Newtons { get; }
}