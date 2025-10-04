namespace Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

public readonly struct Force
{
    public static Force Zero { get; } = FromNewtons(0);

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

    public static Force operator +(Force f1, Force f2)
    {
        return FromNewtons(f1.Newtons + f2.Newtons);
    }

    public static bool operator <(Force f1, Force f2)
    {
        return f1.Newtons < f2.Newtons;
    }

    public static bool operator >(Force f1, Force f2)
    {
        return f1.Newtons > f2.Newtons;
    }

    public static bool operator <=(Force f1, Force f2)
    {
        return f1.Newtons < f2.Newtons;
    }

    public static bool operator >=(Force f1, Force f2)
    {
        return f1.Newtons > f2.Newtons;
    }

    public static Force operator -(Force f1)
    {
        return FromNewtons(-f1.Newtons);
    }

    public override string ToString()
    {
        return Newtons + "newtons";
    }
}