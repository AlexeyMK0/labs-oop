using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

public class RailRideError : IRailError
{
    public RailRideError(IRideError rideError)
    {
        Reason = rideError;
    }

    public IRideError Reason { get; }

    public override string ToString()
    {
        return "Error during ride: " + Reason;
    }
}