using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

public class ApplyForceError : IRailError
{
    public ApplyForceError(Force appliedForce)
    {
        AppliedForce = appliedForce;
    }

    public Force AppliedForce { get; }

    public override string ToString()
    {
        return "Couldn't applied force: " + AppliedForce;
    }
}