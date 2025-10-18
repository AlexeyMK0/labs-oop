using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails.RailErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public abstract record TrainProcessingResult
{
    private TrainProcessingResult() { }

    public sealed record Failure(IRailError Reason) : TrainProcessingResult;

    public sealed record Success(PhysicalValues.Time Time) : TrainProcessingResult;
}