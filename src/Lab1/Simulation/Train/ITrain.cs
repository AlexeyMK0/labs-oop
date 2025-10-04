using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public interface ITrain
{
    Force MaxForce { get; }

    Mass Mass { get; }

    Speed Speed { get; }

    Acceleration Acceleration { get; }

    RideResult Ride(Length length);

    bool ApplyForce(Force force);
}