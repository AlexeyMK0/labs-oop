using Itmo.ObjectOrientedProgramming.Lab1.PhysicalValues;

namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public class AllMovedFixedTimeLoadStrategy : IPassengerLoadStrategy
{
    public AllMovedFixedTimeLoadStrategy(Time loadTime)
    {
        if (loadTime.Seconds < 0)
        {
            throw new ArgumentException("Time must be non-negative");
        }

        LoadTime = loadTime;
    }

    public Time LoadTime { get; }

    public PassengerLoadResult LoadPassengers(IPassengerCarrier passengerCarrier, PassengerFlow passengerFlow)
    {
        PassengerFlow deltaPassengerFlow = CalculateDeltaFlow(passengerCarrier, passengerFlow);
        passengerCarrier.LoadPassengers(deltaPassengerFlow);
        return new PassengerLoadResult.Success(LoadTime);
    }

    private PassengerFlow CalculateDeltaFlow(IPassengerCarrier passengerCarrier, PassengerFlow passengerFlow)
    {
        int passengerOut = Math.Min(passengerFlow.PassengerOut, passengerCarrier.PassengerNumber);
        int passengersAfterOut = passengerCarrier.PassengerNumber - passengerOut;
        int passengerIn = Math.Min(passengerFlow.PassengerIn, passengerCarrier.MaxPassengerNumber - passengersAfterOut);
        return new PassengerFlow(passengerIn, passengerOut);
    }
}