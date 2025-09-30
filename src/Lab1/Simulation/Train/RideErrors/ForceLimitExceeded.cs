using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

public class ForceLimitExceeded : IRideError
{
    public ForceLimitExceeded(Force maxForce, Force appliedForce)
    {
        MaxForce = maxForce;
        AppliedForce = appliedForce;
    }

    public Force MaxForce { get; }

    public Force AppliedForce { get; }

    public override string ToString()
    {
        return "Force limit exceeded. MaxForce is " + MaxForce.Newtons + " newtons, got: " + AppliedForce.Newtons;
    }
}