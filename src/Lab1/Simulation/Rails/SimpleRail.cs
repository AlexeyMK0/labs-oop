using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class SimpleRail : IRail
{
    public SimpleRail(PhysicalValues.Length length)
    {
        Length = length;
    }

    public PhysicalValues.Length Length { get; }

    public TrainProcessingResult ProcessTrain(ITrain train, PhysicalValues.Time accuracy)
    {
        var tm = PhysicalValues.Time.FromSeconds(0);

        RideResult rideResult = train.Ride(Length, PhysicalValues.Force.FromNewtons(0), accuracy);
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