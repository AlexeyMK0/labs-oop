namespace Itmo.ObjectOrientedProgramming.Lab1.Simulation.Passengers;

public interface IPassengerCarrier
{
    uint PassengerNumber { get; }

    uint MaxPassengerNumber { get; }

    bool CanTakePassengers(PassengerFlow passengerFlow);

    bool LoadPassengers(PassengerFlow passengerFlow);
}