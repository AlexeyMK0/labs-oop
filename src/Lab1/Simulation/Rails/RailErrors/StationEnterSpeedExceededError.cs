using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

public class StationEnterSpeedExceededError : IRailError
{
    public StationEnterSpeedExceededError(Speed maxSpeed, Speed realSpeed)
    {
        MaxSpeed = maxSpeed;
        RealSpeed = realSpeed;
    }

    public Speed MaxSpeed { get; }

    public Speed RealSpeed { get; }

    public override string ToString()
    {
        return "Speed limit on station exceeded. MaxSpeed is " + MaxSpeed.MetresPerSecond + " m/s, got: " + RealSpeed.MetresPerSecond;
    }
}