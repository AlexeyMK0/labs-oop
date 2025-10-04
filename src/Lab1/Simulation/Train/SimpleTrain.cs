using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public class SimpleTrain : ITrain
{
    private readonly Time _accuracy;

    private Force _currentForce;

    public SimpleTrain(Force maxForce, Mass trainMass, Time accuracy, int maxPassengerNumber = 0)
    {
        if (maxPassengerNumber < 0)
        {
            throw new ArgumentException("maxPassengerNumber must be non-negative");
        }

        _currentForce = Force.Zero;
        _accuracy = accuracy;
        Mass = trainMass;
        MaxForce = maxForce;
    }

    public Mass Mass { get; }

    public Force MaxForce { get; }

    public Speed Speed { get; private set; }

    public Acceleration Acceleration { get; private set; }

    /*
    ***************************************
    ************ITrain Methods*************
    ***************************************
    */

    public bool ApplyForce(Force force)
    {
        if (!CanApplyForce(force))
        {
            return false;
        }

        _currentForce += force;
        RecalculateAcceleration(_currentForce);

        return true;
    }

    public RideResult Ride(Length length)
    {
        Time time = Time.Zero;
        Length distanceFromBegin = Length.Zero;

        while (distanceFromBegin < length)
        {
            RecalculateSpeed(_accuracy);
            Length coveredDistance = CalculateCoveredDistance(_accuracy);
            if (IsStopped(coveredDistance))
            {
                return new RideResult.Failure(new UnexpectedStopError(distanceFromBegin));
            }

            time += _accuracy;
            distanceFromBegin += coveredDistance;
        }

        return new RideResult.Success(time);
    }

    private bool CanApplyForce(Force force)
    {
        return (force + _currentForce).Abs() <= MaxForce;
    }

    private bool IsStopped(Length coveredDistance)
    {
        return coveredDistance <= Length.Zero;
    }

    private void RecalculateAcceleration(Force force)
    {
        Acceleration = Acceleration.Create(force, Mass);
    }

    private void RecalculateSpeed(Time timePeriod)
    {
        Speed += Speed.Create(timePeriod, Acceleration);
    }

    private Length CalculateCoveredDistance(Time timePeriod)
    {
        return Length.Create(timePeriod, Speed);
    }
}