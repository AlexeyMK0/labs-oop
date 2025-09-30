namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public abstract record PassengerLoadResult
{
    private PassengerLoadResult() { }

    public sealed record Success(PhysicalValues.Time Time) : PassengerLoadResult { }

    public sealed record Failure(string Reason) : PassengerLoadResult { }
}