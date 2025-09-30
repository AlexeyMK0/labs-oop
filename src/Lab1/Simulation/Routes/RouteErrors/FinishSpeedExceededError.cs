using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes.RouteErrors;

public class FinishSpeedExceededError : IRouteError
{
    public FinishSpeedExceededError(Speed maxSpeed, Speed realSpeed)
    {
        MaxSpeed = maxSpeed;
        RealSpeed = realSpeed;
    }

    public Speed MaxSpeed { get; }

    public Speed RealSpeed { get; }

    public override string ToString()
    {
        return "Speed limit in the end of route exceeded. MaxSpeed is " + MaxSpeed.MetresPerSecond + " m/s, got: " + RealSpeed.MetresPerSecond;
    }
}