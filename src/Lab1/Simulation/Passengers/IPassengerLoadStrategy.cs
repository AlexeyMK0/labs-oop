namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public interface IPassengerLoadStrategy
{
    PassengerLoadResult LoadPassengers(IPassengerCarrier passengerCarrier, PassengerFlow passengerFlow);
}