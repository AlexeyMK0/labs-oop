using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes.RouteErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation;

public abstract record SimulationResult
{
    private SimulationResult() { }

    public sealed record Success(PhysicalValues.Time Time) : SimulationResult { }

    public sealed record Failure(IRouteError? Reason) : SimulationResult { }
}