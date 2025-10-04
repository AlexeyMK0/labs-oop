using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class ForceRail : IRail
{
    private readonly Length _length;

    public ForceRail(Length length, Force appliedForce)
    {
        _length = length;
        AppliedForce = appliedForce;
    }

    public Force AppliedForce { get; }

    public TrainProcessingResult ProcessTrain(ITrain train)
    {
        if (!train.ApplyForce(AppliedForce))
        {
            return new TrainProcessingResult.Failure(new ApplyForceError(AppliedForce));
        }

        RideResult rideResult = train.Ride(_length);
        if (rideResult is RideResult.Success successResult)
        {
            if (!train.ApplyForce(-AppliedForce))
            {
                return new TrainProcessingResult.Failure(new ApplyForceError(-AppliedForce));
            }

            return new TrainProcessingResult.Success(successResult.Time);
        }
        else if (rideResult is RideResult.Failure failureResult)
        {
            return new TrainProcessingResult.Failure(new RailRideError(failureResult.Reason));
        }

        return new TrainProcessingResult.Failure(new UncheckedResultError(rideResult));
    }
}