using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

public class UncheckedResultError : IRailError
{
    public UncheckedResultError(RideResult rideResult)
    {
        UncheckedResult = rideResult;
    }

    public RideResult UncheckedResult { get; }

    public override string ToString()
    {
        return "Unchecked ride result: " + UncheckedResult;
    }
}