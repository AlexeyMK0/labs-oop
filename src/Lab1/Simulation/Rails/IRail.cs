using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Rails;

public interface IRail
{
    PhysicalValues.Length Length { get; }

    TrainProcessingResult ProcessTrain(ITrain train, PhysicalValues.Time accuracy);
}