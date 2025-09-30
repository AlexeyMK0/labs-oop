using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;
using Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train.RideErrors;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Train;

public class PassengerTrain : ITrain, IPassengerCarrier
{
    public PassengerTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass emptyTrainMass, uint maxPassengerNumber)
        : this(maxForce, emptyTrainMass, maxPassengerNumber, PhysicalValues.Mass.FromKilograms(80))
    { }

    public PassengerTrain(PhysicalValues.Force maxForce, PhysicalValues.Mass emptyTrainMass, uint maxPassengerNumber, PhysicalValues.Mass passengerAverageMass)
    {
        EmptyTrainMass = emptyTrainMass;
        MaxForce = maxForce;
        MaxPassengerNumber = maxPassengerNumber;
        PassengerWeight = passengerAverageMass;
    }

    public uint PassengerNumber { get; private set; }

    public uint MaxPassengerNumber { get; }

    public PhysicalValues.Mass PassengerWeight { get; }

    public PhysicalValues.Mass EmptyTrainMass { get; }

    public PhysicalValues.Mass Mass
        => PhysicalValues.Mass.FromKilograms(EmptyTrainMass.Kilograms + (PassengerWeight.Kilograms * PassengerNumber));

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

            // TODO: add operator + for Length
            distanceFromBegin = PhysicalValues.Length.FromMetres(distanceFromBegin.Metres + coveredDistance.Metres);
        }

        return new RideResult.Success(time);
    }

    private bool IsStopped(PhysicalValues.Length coveredDistance)
    {
        return coveredDistance.Metres <= 0;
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
        // TODO: Create Speed.FromTimeAndAcceleration
        Speed = PhysicalValues.Speed.FromMetresPerSecond(
            Speed.MetresPerSecond + (timePeriod.Seconds * Acceleration.MetresPerSquareSecond));
    }

    private PhysicalValues.Length CalculateCoveredDistance(PhysicalValues.Time timePeriod)
    {
        return PhysicalValues.Length.FromMetres(
            timePeriod.Seconds * Speed.MetresPerSecond);
    }
}