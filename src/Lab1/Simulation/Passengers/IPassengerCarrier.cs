namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public interface IPassengerCarrier
{
    int PassengerNumber { get; }

    int MaxPassengerNumber { get; }

    bool CanTakePassengers(PassengerFlow passengerFlow);

    bool LoadPassengers(PassengerFlow passengerFlow);
}