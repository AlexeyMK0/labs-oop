using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public class Station : IRail
{
    private readonly IPassengerLoadStrategy _loadStrategy;

    private readonly PassengerFlow _passengerFlow;

    public Station(PhysicalValues.Speed maxSpeed, IPassengerLoadStrategy loadStrategy, PassengerFlow passengerFlow)
    {
        MaxSpeed = maxSpeed;
        _loadStrategy = loadStrategy;
        _passengerFlow = passengerFlow;
    }

    public PhysicalValues.Length Length { get; }

    public PhysicalValues.Speed MaxSpeed { get; }

    public TrainProcessingResult ProcessTrain(ITrain train, PhysicalValues.Time accuracy)
    {
        if (!ValidateTrainEnterSpeed(train))
        {
            return new TrainProcessingResult.Failure(new StationEnterSpeedExceededError(MaxSpeed, train.Speed));
        }

        var timeSpent = PhysicalValues.Time.FromSeconds(0);

        if (train is IPassengerCarrier passengerCarrier)
        {
            PassengerLoadResult loadResult = LoadPassengers(passengerCarrier);
            if (loadResult is PassengerLoadResult.Success successLoadResult)
            {
                timeSpent += successLoadResult.Time;
            }
            else
            {
                string message = GetErrorMessageFromPassengerLoadResult(loadResult);
                return new TrainProcessingResult.Failure(new PassengerLoadError(message));
            }
        }

        TrainProcessingResult stopResult = ProcessTrainStop(train, accuracy);
        if (stopResult is TrainProcessingResult.Success successResult)
        {
            return new TrainProcessingResult.Success(successResult.Time + timeSpent);
        }
        else
        {
            return stopResult;
        }
    }

    private string GetErrorMessageFromPassengerLoadResult(PassengerLoadResult loadResult)
    {
        return loadResult is PassengerLoadResult.Failure failureResult ?
            failureResult.Reason : string.Empty;
    }

    private PassengerLoadResult LoadPassengers(IPassengerCarrier passengerCarrier)
    {
        return _loadStrategy.LoadPassengers(passengerCarrier, _passengerFlow);
    }

    private bool ValidateTrainEnterSpeed(ITrain train)
    {
        return train.Speed.MetresPerSecond <= MaxSpeed.MetresPerSecond;
    }

    private TrainProcessingResult.Success ProcessTrainStop(ITrain train, PhysicalValues.Time accuracy)
    {
        return new TrainProcessingResult.Success(PhysicalValues.Time.FromSeconds(0));
    }
}