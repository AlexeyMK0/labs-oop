using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public class SimpleTrain : ITrain
{
    public SimpleTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass mass)
    {
        MaxForce = maxForce;
        Mass = mass;
        Speed = PhysicalValues.Speed.FromMetresPerSecond(0);
        Acceleration = PhysicalValues.Acceleration.FromMetresPerSquareSecond(0);
    }

    public PhysicalValues.Force MaxForce { get; }

    public PhysicalValues.Mass Mass { get; }

    public PhysicalValues.Speed Speed { get; private set; }

    public PhysicalValues.Acceleration Acceleration { get; private set; }

    public RideResult Ride(PhysicalValues.Length length, PhysicalValues.Force force, PhysicalValues.Time accuracy)
    {
        if (Math.Abs(force.Newtons) > MaxForce.Newtons)
        {
            return new RideResult.Failure(new ForceLimitExceeded(MaxForce, force));
        }

        RecalculateAcceleration(force);
        var time = PhysicalValues.Time.FromSeconds(0);
        var distanceFromBegin = PhysicalValues.Length.FromMetres(0);

        // TODO: argumetns validation
        while (distanceFromBegin.Metres < length.Metres)
        {
            RecalculateSpeed(accuracy);
            PhysicalValues.Length coveredDistance = CalculateCoveredDistance(accuracy);
            if (IsStopped(coveredDistance))
            {
                return new RideResult.Failure(new UnexpectedStopError(distanceFromBegin));
            }

            time += accuracy;
            distanceFromBegin = PhysicalValues.Length.FromMetres(distanceFromBegin.Metres + coveredDistance.Metres);
        }

        return new RideResult.Success(time);
    }

    private bool IsStopped(PhysicalValues.Length coveredDistance)
    {
        return coveredDistance.Metres <= 0;
    }

    private void RecalculateAcceleration(PhysicalValues.Force force)
    {
        Acceleration = PhysicalCalculation.GetAcceleration(force, Mass);
    }

    private void RecalculateSpeed(PhysicalValues.Time timePeriod)
    {
        // TODO: change on Speed.Create
        Speed = PhysicalValues.Speed.FromMetresPerSecond(
            Speed.MetresPerSecond + (timePeriod.Seconds * Acceleration.MetresPerSquareSecond));
    }

    private PhysicalValues.Length CalculateCoveredDistance(PhysicalValues.Time timePeriod)
    {
        // TODO: change on Length.Create
        return PhysicalValues.Length.FromMetres(
            timePeriod.Seconds * Speed.MetresPerSecond);
    }
}