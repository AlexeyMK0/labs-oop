using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class ForceRail : IRail
{
    public ForceRail(PhysicalValues.Length length, PhysicalValues.Force appliedForce)
    {
        Length = length;
        AppliedForce = appliedForce;
    }

    public PhysicalValues.Length Length { get; }

    public PhysicalValues.Force AppliedForce { get; }

    public TrainProcessingResult ProcessTrain(ITrain train, PhysicalValues.Time accuracy)
    {
        RideResult rideResult = train.Ride(Length, AppliedForce, accuracy);
        if (rideResult is RideResult.Success successResult)
        {
            return new TrainProcessingResult.Success(successResult.Time);
        }
        else if (rideResult is RideResult.Failure failureResult)
        {
            return new TrainProcessingResult.Failure(new RailRideError(failureResult.Reason));
        }

        return new TrainProcessingResult.Failure(new UncheckedResultError(rideResult));
    }
}