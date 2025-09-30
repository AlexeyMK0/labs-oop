using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1;

public class PhysicalCalculation
{
    public static Acceleration GetAcceleration(Force force, Mass mass)
    {
        return Acceleration.FromMetresPerSquareSecond(force.Newtons / mass.Kilograms);
    }
}