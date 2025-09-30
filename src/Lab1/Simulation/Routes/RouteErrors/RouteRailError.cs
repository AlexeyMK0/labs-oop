using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes.RouteErrors;

public class RouteRailError : IRouteError
{
    public RouteRailError(IRailError railError, int railIndex)
    {
        Reason = railError;
        RailIndex = railIndex;
    }

    public IRailError Reason { get; }

    public int RailIndex { get; }

    public override string ToString()
    {
        return "Error in rail " + RailIndex + ": " + Reason;
    }
}