namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public interface ITrain
{
    PhysicalValues.Force MaxForce { get; }

    PhysicalValues.Mass Mass { get; }

    PhysicalValues.Speed Speed { get; }

    PhysicalValues.Acceleration Acceleration { get; }

    RideResult Ride(PhysicalValues.Length length, PhysicalValues.Force force, PhysicalValues.Time accuracy);
}