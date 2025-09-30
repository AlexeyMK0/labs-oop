using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes.RouteErrors;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Routes;

public class Route
{
    private readonly IEnumerable<IRail> _rails;

    public Route(Speed maxFinishSpeed, IEnumerable<IRail> rails)
    {
        MaxFinishSpeed = maxFinishSpeed;
        _rails = rails;
    }

    public Speed MaxFinishSpeed { get; }

    public SimulationResult Simulate(ITrain train, Time accuracy)
    {
        SimulationResult rideResult = BringTrainThoughRails(train, accuracy);
        if (rideResult is not SimulationResult.Success)
        {
            return rideResult;
        }

        if (!ValidateTrainFinish(train))
        {
            return new SimulationResult.Failure(new FinishSpeedExceededError(MaxFinishSpeed, train.Speed));
        }

        return rideResult;
    }

    private SimulationResult BringTrainThoughRails(ITrain train, Time accuracy)
    {
        var time = Time.FromSeconds(0);
        int railIndex = 0;
        foreach (IRail rail in _rails)
        {
            Debug.Printer.PrintLine(time);
            ++railIndex;
            TrainProcessingResult simulationResult = rail.ProcessTrain(train, accuracy);
            if (simulationResult is TrainProcessingResult.Success successResult)
            {
                time += successResult.Time;
            }
            else
            {
                return simulationResult is TrainProcessingResult.Failure failureResult
                    ? new SimulationResult.Failure(new RouteRailError(failureResult.Reason, railIndex))
                    : new SimulationResult.Failure(null);
            }
        }

        return new SimulationResult.Success(time);
    }

    private bool ValidateTrainFinish(ITrain train)
    {
        return train.Speed.MetresPerSecond <= MaxFinishSpeed.MetresPerSecond;
    }
}