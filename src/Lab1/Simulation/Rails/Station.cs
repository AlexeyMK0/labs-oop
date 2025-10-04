using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class Station : IRail
{
    private readonly Time _loadTime;

    public Station(Speed maxSpeed, Time loadTime)
    {
        MaxSpeed = maxSpeed;
        _loadTime = loadTime;
    }

    public Length Length { get; }

    public Speed MaxSpeed { get; }

    public TrainProcessingResult ProcessTrain(ITrain train)
    {
        if (!ValidateTrainEnterSpeed(train))
        {
            return new TrainProcessingResult.Failure(new StationEnterSpeedExceededError(MaxSpeed, train.Speed));
        }

        Time timeSpent = Time.Zero;

        timeSpent += _loadTime;

        TrainProcessingResult stopResult = ProcessTrainStop(train);
        if (stopResult is TrainProcessingResult.Success successResult)
        {
            return new TrainProcessingResult.Success(successResult.Time + timeSpent);
        }
        else
        {
            return stopResult;
        }
    }

    private bool ValidateTrainEnterSpeed(ITrain train)
    {
        return train.Speed <= MaxSpeed;
    }

    private TrainProcessingResult.Success ProcessTrainStop(ITrain train)
    {
        return new TrainProcessingResult.Success(Time.Zero);
    }
}