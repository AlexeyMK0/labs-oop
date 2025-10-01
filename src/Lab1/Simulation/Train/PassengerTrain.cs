using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public class PassengerTrain : ITrain, IPassengerCarrier
{
    public PassengerTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass emptyTrainMass, int maxPassengerNumber)
        : this(maxForce, emptyTrainMass, maxPassengerNumber, PhysicalValues.Mass.FromKilograms(80))
    { }

    public PassengerTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass unloadedTrainMass, int maxPassengerNumber, PhysicalValues.Mass passengerAverageMass)
    {
        if (maxPassengerNumber < 0)
        {
            throw new ArgumentException("maxPassengerNumber must be non-negative");
        }

        UnloadedTrainMass = unloadedTrainMass;
        MaxForce = maxForce;
        MaxPassengerNumber = maxPassengerNumber;
        PassengerWeight = passengerAverageMass;
    }

    public int PassengerNumber { get; private set; }

    public int MaxPassengerNumber { get; }

    public PhysicalValues.Mass PassengerWeight { get; }

    public PhysicalValues.Mass UnloadedTrainMass { get; }

    public PhysicalValues.Mass Mass
        => UnloadedTrainMass + PassengerWeight.WithCoef(PassengerNumber);

    public PhysicalValues.Force MaxForce { get; }

    public PhysicalValues.Speed Speed { get; private set; }

    public PhysicalValues.Acceleration Acceleration { get; private set; }

    /*
    ***************************************
    *******IPassengerCarrier Methods*******
    ***************************************
    */
    public bool CanTakePassengers(PassengerFlow passengerFlow)
    {
        return passengerFlow.PassengerOut <= PassengerNumber
            && PassengerNumber - passengerFlow.PassengerOut + passengerFlow.PassengerIn <= MaxPassengerNumber;
    }

    public bool LoadPassengers(PassengerFlow passengerFlow)
    {
        if (!CanTakePassengers(passengerFlow))
        {
            // TODO: proccess error
            return false;
        }

        RecalculatePassengers(passengerFlow);
        return true;
    }

    /*
    ***************************************
    ************ITrain Methods*************
    ***************************************
    */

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

    private void RecalculatePassengers(PassengerFlow passengerFlow)
    {
        PassengerNumber -= passengerFlow.PassengerOut;
        PassengerNumber += passengerFlow.PassengerIn;
    }

    private void RecalculateAcceleration(PhysicalValues.Force force)
    {
        Acceleration = PhysicalCalculation.GetAcceleration(force, Mass);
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