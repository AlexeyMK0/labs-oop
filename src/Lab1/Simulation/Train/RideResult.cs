using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public abstract record RideResult
{
    private RideResult() { }

    public sealed record Failure(IRideError Reason) : RideResult { }

    public sealed record Success(PhysicalValues.Time Time) : RideResult { }
}