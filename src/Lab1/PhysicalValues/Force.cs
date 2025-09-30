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

    public Force Abs() => FromNewtons(Math.Abs(Newtons));

    public static bool operator <(Force f1, Force f2)
    {
        return f1.Newtons < f2.Newtons;
    }

    public static bool operator >(Force f1, Force f2)
    {
        return f1.Newtons > f2.Newtons;
    }
}