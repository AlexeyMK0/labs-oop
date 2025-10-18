using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

public class UnexpectedStopError : IRideError
{
    public UnexpectedStopError(Length coveredDistance)
    {
        CoveredDistance = coveredDistance;
    }

    public Length CoveredDistance { get; }

    public override string ToString()
    {
        return "Unexpected stop at " + CoveredDistance.Metres + " metres";
    }
}