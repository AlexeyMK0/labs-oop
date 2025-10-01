using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public class SimpleTrain : ITrain
{
    public SimpleTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass mass)
    {
        MaxForce = maxForce;
        Mass = mass;
        Speed = PhysicalValues.Speed.Zero;
        Acceleration = PhysicalValues.Acceleration.Zero;
    }

    public PhysicalValues.Force MaxForce { get; }

    public PhysicalValues.Mass Mass { get; }

    public PhysicalValues.Speed Speed { get; private set; }

    public PhysicalValues.Acceleration Acceleration { get; private set; }

    public RideResult Ride(PhysicalValues.Length length, PhysicalValues.Force force, PhysicalValues.Time accuracy)
    {
        if (force.Abs() > MaxForce)
        {
            return new RideResult.Failure(new ForceLimitExceeded(MaxForce, force));
        }

        RecalculateAcceleration(force);
        PhysicalValues.Time time = PhysicalValues.Time.Zero;
        PhysicalValues.Length distanceFromBegin = PhysicalValues.Length.Zero;

        // TODO: argumetns validation
        while (distanceFromBegin < length)
        {
            RecalculateSpeed(accuracy);
            PhysicalValues.Length coveredDistance = CalculateCoveredDistance(accuracy);
            if (IsStopped(coveredDistance))
            {
                return new RideResult.Failure(new UnexpectedStopError(distanceFromBegin));
            }

            time += accuracy;
            distanceFromBegin += coveredDistance;
        }

        return new RideResult.Success(time);
    }

    private bool IsStopped(PhysicalValues.Length coveredDistance)
    {
        return coveredDistance <= PhysicalValues.Length.Zero;
    }

    private void RecalculateAcceleration(PhysicalValues.Force force)
    {
        Acceleration = PhysicalValues.Acceleration.Create(force, Mass);
    }

    private void RecalculateSpeed(PhysicalValues.Time timePeriod)
    {
        Speed += PhysicalValues.Speed.Create(timePeriod, Acceleration);
    }

    private PhysicalValues.Length CalculateCoveredDistance(PhysicalValues.Time timePeriod)
    {
        return PhysicalValues.Length.Create(timePeriod, Speed);
    }
}