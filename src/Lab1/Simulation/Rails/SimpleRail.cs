using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class SimpleRail : IRail
{
    private readonly Length _length;

    public SimpleRail(Length length)
    {
        _length = length;
    }

    public TrainProcessingResult ProcessTrain(ITrain train)
    {
        Time tm = Time.Zero;

        RideResult rideResult = train.Ride(_length);
        if (rideResult is RideResult.Success successResult)
        {
            tm = successResult.Time;
        }
        else if (rideResult is RideResult.Failure failureResult)
        {
            return new TrainProcessingResult.Failure(new RailErrors.RailRideError(failureResult.Reason));
        }

        return new TrainProcessingResult.Success(tm);
    }
}